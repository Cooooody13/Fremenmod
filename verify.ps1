param([string]$Game = 'C:\Program Files (x86)\Steam\steamapps\common\Kenshi')
$ErrorActionPreference='Stop'
if ([Environment]::Is64BitProcess) {
    & "$env:WINDIR\SysWOW64\WindowsPowerShell\v1.0\powershell.exe" -NoProfile -ExecutionPolicy RemoteSigned -File $PSCommandPath -Game $Game
    exit $LASTEXITCODE
}
Set-Location $PSScriptRoot
& node build.cjs --test
if ($LASTEXITCODE) {throw 'Build failed'}
$manifest=Get-Content .test\manifest.json -Encoding UTF8 -Raw | ConvertFrom-Json
$mod=Join-Path $PSScriptRoot 'Fremen\Fremen.mod'
[void][Reflection.Assembly]::LoadFrom("$Game\forgotten construction set.exe")
[Environment]::CurrentDirectory=$Game
function Read-GameFile($g,$path) {
    if (!$g.load($path,'BASE',$false,$false)) {throw "Cannot load $path"}
}
function Test-Profile($g,$alreadyLoaded=$false) {
    if(!$alreadyLoaded){
    foreach($row in $manifest.records) {
        $i=$g.getItem($row.id)
        if ($row.flags -eq 0 -and $null -ne $i) { throw "Duplicate $($row.id)" }
        if ($row.flags -ne 0 -and ($null -eq $i -or [int]$i.type -ne $row.type)) {throw "Missing base $($row.id)"}
    }
    Read-GameFile $g $mod
    }
    foreach($row in $manifest.records) {
        $i=$g.getItem($row.id)
        if ($i.Name -cne $row.name -or [int]$i.type -ne $row.type) {throw "Record mismatch $($row.id)"}
        foreach($key in $row.fields.psobject.Properties) {
            $got=$i.get_Bah($key.Name)
            if($got -is [single] -and $got -eq [single]$key.Value){continue}
            if($got -is [single] -or [string]$got -cne [string]$key.Value){throw "Field mismatch $($row.id) $($key.Name) $got vs $($key.Value)"}
        }
        foreach($list in $row.refs.psobject.Properties){
            foreach($ref in $list.Value) {
                $to=$ref[0]
                if ($null -eq $g.getItem($to) -or !$i.hasReferenceTo($list.Name,$to)){throw "Broken link to $to"}
                $v=$i.getReferenceValue($list.Name,[string]$to)
                if ($v.v0 -ne [int]$ref[1] -or $v.v1 -ne [int]$ref[2] -or $v.v2 -ne [int]$ref[3]){throw "Bad link values $to"}
            }
        }
    }
    foreach($target in $manifest.targets) {
        $world=$g.getItem("$($target[0])-Dialogue.mod")
        $npc=$g.getItem("$($target[1])-Dialogue.mod")
        if (!$npc.get_Bah('unique') -or $npc.Name -ne $target[2] -or !$world.get_Bah('player involvement') -or
            $world.getReferenceCount('NPC is') -ne 1 -or $world.getReferenceID('NPC is',0) -ne $npc.stringID -or
            $world.getReferenceValue('NPC is',0).v0 -ne 0) {throw "World state mismatch $($target[2])"}
    }
    "OK: $($manifest.records.Count) records, all links and 6 noble death conditions."
}
function New-BaseData {
    $g=New-Object forgotten_construction_set.GameData
    foreach($name in 'gamedata.base','Newwworld.mod','Dialogue.mod','rebirth.mod') {Read-GameFile $g "$Game\data\$name"}
    return $g
}
$paths=@{}
foreach($root in "$Game\..\..\workshop\content\233860","$Game\mods"){
    if(Test-Path $root) {foreach($file in Get-ChildItem $root -File -Recurse -Filter *.mod){$paths[$file.Name]=$file.FullName}}
}
$order=@(Get-Content "$Game\data\mods.cfg" | Where-Object {$_ -and $_ -ne 'Fremen.mod'})
'Base game'
Test-Profile (New-BaseData)
$g=New-BaseData
foreach($name in $order){
    if (!$paths.ContainsKey($name)){throw "Not found: $name"}
    $one=New-Object forgotten_construction_set.GameData
    Read-GameFile $one $paths[$name]
    foreach($row in $manifest.records){
        $i=$one.getItem($row.id)
        if ($null -eq $i){continue}
        $keys=foreach($kv in $i.GetEnumerator()){$kv.Key}
        "Shared record: $name / $($row.id) / $keys / $($i.referenceLists() -join ',')"
        foreach($key in $row.fields.psobject.Properties.Name){
            if ($keys -contains $key){throw "Same field in $name / $key"}
        }
        foreach($list in $row.refs.psobject.Properties){
            foreach($ref in $list.Value){if($i.hasReferenceTo($list.Name,$ref[0])){throw "Same link in $name"}}
        }
    }
    Read-GameFile $g $paths[$name]
}
"Stress test with Fremen last after $($order.Count) mods"
Test-Profile $g
$live=New-BaseData
foreach($name in (Get-Content "$Game\data\mods.cfg")){
    if(!$name){continue}
    if($name -eq 'Fremen.mod'){Read-GameFile $live $mod}
    else{Read-GameFile $live $paths[$name]}
}
if((Get-Content "$Game\data\mods.cfg") -contains 'Fremen.mod'){
    "Active load order"
    Test-Profile $live $true
}
if($paths.ContainsKey('KUO Standalone.mod') -and $order -notcontains 'KUO Standalone.mod'){
    "Isolated compatibility profile with KUO first"
    $alt=New-BaseData
    Read-GameFile $alt $paths['KUO Standalone.mod']
    Test-Profile $alt
}

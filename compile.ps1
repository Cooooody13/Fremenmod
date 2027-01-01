param([string]$Meitou="$env:USERPROFILE\AppData\Local\Meitou\versions\0.60.0",[switch]$Test)
$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
Add-Type -AssemblyName Microsoft.CodeAnalysis.CSharp
$refs=[Microsoft.CodeAnalysis.MetadataReference[]]@(foreach($dll in Get-ChildItem "$Meitou\*.dll" |Where-Object Name -NotLike *.Native.dll |Where-Object Name -Match '^(System\.|Meitou\.|MeitouClient.dll|Microsoft\.CSharp|netstandard|mscorlib|0Harmony)'){
    [Microsoft.CodeAnalysis.MetadataReference]::CreateFromFile($dll.FullName)
})
$out='Fremen'
$src=[IO.File]::ReadAllText("$pwd\Delivery.cs")+"`n"+[IO.File]::ReadAllText("$pwd\SietchTrade.cs")
$src+="`n"+[IO.File]::ReadAllText("$pwd\Village.cs")
$src+="`n"+[IO.File]::ReadAllText("$pwd\Desert.cs")
$src+="`n"+[IO.File]::ReadAllText("$pwd\Succession.cs")
if ($Test) {
    $out='.test\Fremen'
    New-Item $out -ItemType Directory -Force | Out-Null
    Copy-Item Fremen\meitou.json,Fremen\Fremen.mod,Fremen\Jamis.bod2 $out
    $src="#define TEST`n"+$src+[IO.File]::ReadAllText("$pwd\DeliveryTests.cs")
}
$tree=[Microsoft.CodeAnalysis.CSharp.CSharpSyntaxTree]::ParseText($src)
$opts=[Microsoft.CodeAnalysis.CSharp.CSharpCompilationOptions]::new([Microsoft.CodeAnalysis.OutputKind]::DynamicallyLinkedLibrary).WithDeterministic($true)
$comp=[Microsoft.CodeAnalysis.CSharp.CSharpCompilation]::Create('FremenDelivery', [Microsoft.CodeAnalysis.SyntaxTree[]]@($tree),$refs,$opts)
$stream=[IO.MemoryStream]::new()
try {
    $result=$comp.Emit($stream)
    foreach($d in $result.Diagnostics){if($d.Severity -in 'Warning','Error'){$d.ToString()}}
    if(!$result.Success){throw 'Compilation failed'}
    [IO.File]::WriteAllBytes("$pwd\$out\FremenDelivery.dll",$stream.ToArray())
}finally{$stream.Dispose()}


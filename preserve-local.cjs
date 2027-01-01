'use strict'
// Retain the exact local FCS header, version, record order and all unrelated records.
const fs=require('node:fs'),assert=require('node:assert/strict')
const {read}=require('./level.cjs')
function mod(path) {
  const file=fs.readFileSync(path)
  let p=8
  if(file.readInt32LE()===17)p+=file.readInt32LE(4)
  else {
    assert.equal(file.readInt32LE(),16)
    for(let i=0;i<4;i++)p+=4+file.readInt32LE(p)
  }
  const data=read(Buffer.concat([file.subarray(0,4),file.subarray(p)]))
  assert.equal(data.tail.length,0)
  const rows=new Map(data.rows.map(row=>[row.id,row]))
  assert.equal(rows.size,data.rows.length)
  return {header:file.subarray(0,p+4),rows}
}
const old=mod('backup/prior-1.8/portable/Fremen.mod')
const local=mod('backup/prior-1.8/installed/Fremen.mod')
const next=mod('Fremen/Fremen.mod')
const out=new Map(local.rows)
for(const [id,row] of next.rows) {
  const baseline=old.rows.get(id)
  if(baseline?.bytes.equals(row.bytes))continue
  if(baseline) {
    const installed=local.rows.get(id)
    assert.deepEqual(installed.refs,baseline.refs,id)
    assert.equal(installed.name,baseline.name)
    assert.deepEqual(installed.fields[5],baseline.fields[5],id)
  } else assert(!out.has(id),id)
  assert([1,13,18,19,52,73,110].includes(row.type),id)
  out.set(id,row)
}
const count=Buffer.alloc(4)
count.writeInt32LE(out.size)
const output='.test/Fremen-local-1.8.mod'
fs.writeFileSync(output,Buffer.concat([local.header,count,...[...out.values()].map(x=>x.bytes)]))
const check=mod(output)
assert(check.header.equals(local.header))
assert.equal(check.rows.size,next.rows.size)
for(const [id,row] of next.rows)assert.deepEqual(Object.fromEntries(row.refs),Object.fromEntries(check.rows.get(id).refs),id)
console.log(check.rows.size, 'records, local header preserved')

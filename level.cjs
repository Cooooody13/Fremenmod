'use strict'
const fs=require('fs'),path=require('path')
const root=path.join(process.env['ProgramFiles(x86)'],'Steam/steamapps/common/Kenshi/data/newland/leveldata')
function read(buf){
 let p=0
 const int=()=>{let n=buf.readInt32LE(p);p+=4;return n}
 const str=()=>{let n=int(); if(n<0||n>500000) throw Error('str '+n+' @'+p); p+=n;return buf.toString('utf8',p-n,p)}
 const float=()=>{let n=buf.readFloatLE(p);p+=4;return n}
 const many=f=>{let n=int();if(n<0||n>1000000)throw Error('n '+n+' @'+p);return Array.from({length:n},f)}
 const version=int(),next=int()
 const rows=many(()=>{
   const start=p
   const row={n:int(),type:int(),num:int(),name:str(),id:str(),flags:int()}
   const types=[()=>buf[p++],float,int,()=>[float(),float(),float()],()=>[float(),float(),float(),float()],str,str]
   row.fields=types.map(fn=>Object.fromEntries(many(()=>[str(),fn()])))
   row.refs=many(()=>[str(),many(()=>[str(),int(),int(),int()])])
   row.instances=many(()=>({id:str(),kind:str(),pos:[float(),float(),float()],rot:[float(),float(),float(),float()],states:many(str)}))
   Object.defineProperty(row,'bytes',{value:buf.subarray(start,p)})
   return row
 })
 return {version,next,rows,tail:buf.slice(p)}
}
module.exports={root,read}
if(require.main===module) {
 let f=process.argv[2]||'Dialogue/zone.35.19.zone'
 let data=read(fs.readFileSync(path.join(root,f)))
 console.log(data.version,data.next,data.rows.length,data.tail.length)
 console.log(JSON.stringify(data.rows.slice(0,2)).slice(0,2600))
}

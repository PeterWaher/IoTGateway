/*! `ini` grammar compiled for Highlight.js 11.13.0 */
var hljsGrammar=(()=>{"use strict";return e=>{const n=e.regex;function a(e,n){
if(e.index>0){const a=e.input[e.index-1]
;if(/[\w.]/.test(a))return void n.ignoreMatch()}
const a=e.input.slice(e.index+e[0].length,e.index+e[0].length+2)
;/^\.\d$/.test(a)&&n.ignoreMatch()}const s={scope:"number",relevance:0,
variants:[{begin:/([+-]+)?[\d]+_[\d_]+/,"on:begin":a},{begin:e.NUMBER_RE,
"on:begin":a}]},i=e.COMMENT();i.variants=[{begin:/;/,end:/$/},{begin:/#/,end:/$/
}];const t={className:"variable",variants:[{begin:/\$[\w\d"][\w\d_]*/},{
begin:/\$\{(.*?)\}/}]},r={className:"literal",
begin:/\bon|off|true|false|yes|no\b/},c={className:"string",
contains:[e.BACKSLASH_ESCAPE],variants:[{begin:"'''",end:"'''",relevance:10},{
begin:'"""',end:'"""',relevance:10},{begin:'"',end:'"'},{begin:"'",end:"'"}]
},l={begin:/\[/,end:/\]/,contains:[i,r,t,c,s,"self"],relevance:0
},o=n.either(/[A-Za-z0-9_-]+/,/"(\\"|[^"])*"/,/'[^']*'/);return{
name:"TOML, also INI",aliases:["toml"],case_insensitive:!0,illegal:/\S/,
contains:[i,{className:"section",begin:/\[+/,end:/\]+/},{
begin:n.concat(o,"(\\s*\\.\\s*",o,")*",n.lookahead(/\s*=\s*[^#\s]/)),
className:"attr",starts:{end:/$/,contains:[i,l,r,t,c,s]}}]}}})()
;export default hljsGrammar;
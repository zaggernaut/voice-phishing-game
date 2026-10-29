/// <reference types="node" />
import { test } from 'node:test'
import assert from 'node:assert/strict'
import type { EventType } from './engine.ts'
import { initialState, reduce } from './engine.ts'
const play = (...events: EventType[]) => events.reduce((s, type) => reduce(s, { type }), initialState())
test('independent confirmation yields A', () => assert.equal(play('START','RECEIVE','ANSWER','LISTEN','END','SOURCE_FOUND','OFFICIAL_DIALED','COMPLETE').result, 'A'))
test('ending without confirmation yields B', () => assert.equal(play('START','RECEIVE','ANSWER','END','COMPLETE').result, 'B'))
test('risk takes precedence over subsequent confirmation', () => assert.equal(play('START','RECEIVE','ANSWER','LISTEN','LISTEN','RISK','SOURCE_FOUND','OFFICIAL_DIALED','COMPLETE').result, 'C'))
test('restart resets logs and flags', () => { const s=play('START','RECEIVE','ANSWER','LISTEN','LISTEN','RISK','COMPLETE','RESTART'); assert.equal(s.result,null); assert.equal(s.risky,false); assert.equal(s.log.length,1) })
test('paused and duplicate events do not advance', () => { const s=play('START','PAUSE','RECEIVE'); assert.equal(s.phase,'waiting'); assert.equal(reduce(s,{type:'RECEIVE'}),s); const ringing=play('START','RECEIVE','RECEIVE'); assert.equal(ringing.log.length,2) })
test('cannot confirm during call or risk before request', () => { const s=play('START','RECEIVE','ANSWER','CONFIRM','RISK'); assert.equal(s.official,false); assert.equal(s.risky,false) })
test('reject, family, verification and replay remain coherent',()=>{const s=play('START','RECEIVE','REJECT','FAMILY','SOURCE_FOUND','OFFICIAL_DIALED','COMPLETE'); assert.equal(s.result,'A'); assert.equal(s.family,true); assert.deepEqual(s.log.map(e=>e.order),[1,2,3,4,5,6,7])})

test('reading a page is not verification, independent call is',()=>{let s=play('START','RECEIVE','REJECT'); s=reduce(s,{type:'SOURCE_FOUND'}); assert.equal(s.official,false); s=reduce(s,{type:'OFFICIAL_DIALED'}); assert.equal(s.official,true)})
test('caller link never verifies; cannot dial official while calling',()=>{const s=play('START','RECEIVE','ANSWER','UNTRUSTED_OPENED','OFFICIAL_DIALED'); assert.equal(s.official,false)})
test('phone activity persists in logs and restart clears sources',()=>{const s=play('START','RECEIVE','REJECT','SOURCE_FOUND','MESSAGE_READ','RESTART'); assert.equal(s.sourceFound,false); assert.equal(s.log.length,1)})

test('following caller request after hanging up is still risky',()=>assert.equal(play('START','RECEIVE','ANSWER','LISTEN','LISTEN','END','RISK','COMPLETE').result,'C'))

test('legacy CHECK CONFIRM cannot grant verification',()=>{const s=play('START','RECEIVE','REJECT','CHECK','CONFIRM','COMPLETE'); assert.equal(s.result,'B')})
test('official dial needs source and ended call',()=>{assert.equal(play('START','RECEIVE','ANSWER','SOURCE_FOUND','OFFICIAL_DIALED').official,false);assert.equal(play('START','RECEIVE','REJECT','OFFICIAL_DIALED').official,false)})

test('message event before delivery is ignored',()=>{const s=play('START');assert.equal(reduce(s,{type:'MESSAGE_READ'}),s)})

test('silent demo ticks deliver one message without inventing choices',()=>{
 let s=play('START','RECEIVE','ANSWER')
 for(let i=0;i<6;i++) s=reduce(s,{type:'CALL_TICK'})
 assert.equal(s.callSeconds,6);assert.equal(s.messageDelivered,true)
 assert.equal(s.dialogue,0);assert.equal(s.risky,false)
 assert.equal(s.log.filter(e=>e.type==='MESSAGE_RECEIVED').length,1)
 assert.equal(s.log.some(e=>['LISTEN','QUESTION','RISK'].includes(e.type)),false)
 s=reduce(s,{type:'END'});assert.equal(reduce(s,{type:'CALL_TICK'}),s)
})
test('demo clock pauses and restart clears message and time',()=>{
 let s=play('START','RECEIVE','ANSWER','CALL_TICK','PAUSE')
 assert.equal(reduce(s,{type:'CALL_TICK'}),s)
 s=reduce(s,{type:'RESTART'});assert.equal(s.callSeconds,0);assert.equal(s.messageDelivered,false)
})

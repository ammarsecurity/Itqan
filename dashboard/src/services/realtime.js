import * as signalR from '@microsoft/signalr'
import { HUB_URL } from '../config'

let connection = null

export function startRealtime(token, handlers = {}) {
  if (connection) stopRealtime()
  connection = new signalR.HubConnectionBuilder()
    .withUrl(`${HUB_URL}?access_token=${token}`)
    .withAutomaticReconnect()
    .configureLogging(signalR.LogLevel.Warning)
    .build()

  if (handlers.onNewPayment) connection.on('NewPayment', handlers.onNewPayment)
  if (handlers.onMessage) connection.on('ReceiveMessage', handlers.onMessage)

  connection.start().catch((e) => console.warn('SignalR', e?.message))
  return connection
}

export function stopRealtime() {
  if (connection) { connection.stop().catch(() => {}); connection = null }
}
export function getConnection() { return connection }

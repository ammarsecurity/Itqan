import * as signalR from '@microsoft/signalr'
import { HUB_URL } from '../config'

let connection = null

export function startRealtime(token, handlers = {}) {
  if (connection) stopRealtime()

  connection = new signalR.HubConnectionBuilder()
    .withUrl(`${HUB_URL}?access_token=${token}`, {
      transport: signalR.HttpTransportType.WebSockets | signalR.HttpTransportType.LongPolling
    })
    .withAutomaticReconnect()
    .configureLogging(signalR.LogLevel.Warning)
    .build()

  if (handlers.onNotification) connection.on('ReceiveNotification', handlers.onNotification)
  if (handlers.onMessage) connection.on('ReceiveMessage', handlers.onMessage)
  if (handlers.onSubscriptionUpdated) connection.on('SubscriptionUpdated', handlers.onSubscriptionUpdated)

  connection.start().catch((e) => console.warn('SignalR connect failed', e?.message))
  return connection
}

export function stopRealtime() {
  if (connection) {
    connection.stop().catch(() => {})
    connection = null
  }
}

export function getConnection() {
  return connection
}

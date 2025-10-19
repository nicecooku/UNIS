const https = require('https');
const fs = require('fs');

const WebSocketServer = require('websocket').server;

const port = 8383
// under current folder there should be a subfoleder named certificates with key and cert files 
const options = {
  cert: fs.readFileSync('certificates/cert.pem'),
  key: fs.readFileSync('certificates/key.pem'),
  passphrase: 'obfuscation'
}

const server = https.createServer(options,function(request, response) {
  response.writeHeader(200);
  response.end();
});
// this will start a webserver https://localhost and listening on port 8383
server.listen(port, (err) => {
  if (err) {
    return console.log('something bad happened', err)
  }

  console.log(`server is listening on ${port}`)
})
// this will create the websocket server
const wss = new WebSocketServer({httpServer:server});
wss.on('request',function(req){
    req.on('requestAccepted',function(conn){
        // this will waiting for the socket message from client side
        conn.on('message',function(msg){
          // if receiving the message, QEManager shoule be poped up
          console.log(`messsage ${JSON.stringify(msg)}`)
          conn.send(msg.utf8Data + " received");
        });
    })
    req.accept(null,req.origin);
})

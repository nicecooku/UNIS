signcode -spc mycredentials.spc -v myprivatekey.pvk -n "UDBServer" -i http://www.crosscert.com -t http://timestamp.verisign.com/scripts/timestamp.dll UDBServer.exe
signcode -spc mycredentials.spc -v myprivatekey.pvk -n "UNIS_Server" -i http://www.crosscert.com -t http://timestamp.verisign.com/scripts/timestamp.dll UNIS_Server.exe
signcode -spc mycredentials.spc -v myprivatekey.pvk -n "UWorkServer" -i http://www.crosscert.com -t http://timestamp.verisign.com/scripts/timestamp.dll UWorkServer.exe
signcode -spc mycredentials.spc -v myprivatekey.pvk -n "UNIS_Access" -i http://www.crosscert.com -t http://timestamp.verisign.com/scripts/timestamp.dll UNIS_Access.exe
signcode -spc mycredentials.spc -v myprivatekey.pvk -n "UNIS_Control" -i http://www.crosscert.com -t http://timestamp.verisign.com/scripts/timestamp.dll UNIS_Control.exe


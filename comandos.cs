using System;
using System.IO.Ports;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
public class HC06ATCommands
{
    private HC06Sender _sender;

    public HC06ATCommands(HC06Sender sender)
    {
        _sender = sender;
    }

    public async Task<string> SendATCommand(string command, int timeoutMs = 5000)
    {
        if (_sender.SendText(command))
        {
            await Task.Delay(500); // Esperar respuesta
            return _sender.ReadResponse(timeoutMs);
        }
        return null;
    }

    public async Task<bool> TestConnection()
    {
        string response = await SendATCommand("AT");
        return response?.Contains("OK") == true;
    }

    public async Task<string> GetDeviceName()
    {
        return await SendATCommand("AT+NAME");
    }

    public async Task<bool> SetDeviceName(string name)
    {
        string response = await SendATCommand($"AT+NAME{name}");
        return response?.Contains("OK") == true;
    }

    public async Task<string> GetBaudRate()
    {
        return await SendATCommand("AT+BAUD");
    }
}
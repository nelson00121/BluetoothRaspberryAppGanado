using System;
using System.IO.Ports;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

public class HC06Sender
{
    private SerialPort _serialPort;
    private bool _isConnected = false;

    public HC06Sender(string portName = "/dev/serial0", int baudRate = 9600)
    {
        try
        {
            _serialPort = new SerialPort(portName, baudRate, Parity.None, 8, StopBits.One);
            _serialPort.ReadTimeout = 5000;
            _serialPort.WriteTimeout = 5000;
            _serialPort.Encoding = Encoding.UTF8;
            
            // Eventos para manejo de datos
            _serialPort.DataReceived += OnDataReceived;
            _serialPort.ErrorReceived += OnErrorReceived;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error al configurar puerto serie: {ex.Message}");
        }
    }

    public bool Connect()
    {
        try
        {
            if (_serialPort != null && !_serialPort.IsOpen)
            {
                _serialPort.Open();
                _isConnected = true;
                Console.WriteLine($"Conectado al HC-06 en {_serialPort.PortName} a {_serialPort.BaudRate} baud");
                
                // Esperar un momento para estabilizar la conexión
                Thread.Sleep(2000);
                return true;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error al conectar: {ex.Message}");
            _isConnected = false;
        }
        return false;
    }

    public bool SendText(string text)
    {
        if (!_isConnected || _serialPort == null || !_serialPort.IsOpen)
        {
            Console.WriteLine("No hay conexión activa");
            return false;
        }

        try
        {
            _serialPort.Write(text);
            Console.WriteLine($"Texto enviado: {text}");
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error al enviar texto: {ex.Message}");
            return false;
        }
    }

    public bool SendLine(string text)
    {
        return SendText(text + "\n");
    }

    public async Task<bool> SendTextAsync(string text)
    {
        return await Task.Run(() => SendText(text));
    }

    public string ReadResponse(int timeoutMs = 5000)
    {
        if (!_isConnected || _serialPort == null || !_serialPort.IsOpen)
        {
            return null;
        }

        try
        {
            _serialPort.ReadTimeout = timeoutMs;
            string response = _serialPort.ReadLine();
            return response.Trim();
        }
        catch (TimeoutException)
        {
            Console.WriteLine("Timeout al leer respuesta");
            return null;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error al leer respuesta: {ex.Message}");
            return null;
        }
    }

    public void Disconnect()
    {
        try
        {
            if (_serialPort != null && _serialPort.IsOpen)
            {
                _serialPort.Close();
                _isConnected = false;
                Console.WriteLine("Conexión cerrada");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error al cerrar conexión: {ex.Message}");
        }
    }

    private void OnDataReceived(object sender, SerialDataReceivedEventArgs e)
    {
        try
        {
            SerialPort sp = (SerialPort)sender;
            string data = sp.ReadExisting();
            if (!string.IsNullOrEmpty(data))
            {
                Console.WriteLine($"Datos recibidos: {data}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error al recibir datos: {ex.Message}");
        }
    }

    private void OnErrorReceived(object sender, SerialErrorReceivedEventArgs e)
    {
        Console.WriteLine($"Error en puerto serie: {e.EventType}");
    }

    public void Dispose()
    {
        Disconnect();
        _serialPort?.Dispose();
    }
}

// Programa principal

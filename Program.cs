using System.Device.Gpio;
using System.Device.Spi;
using Iot.Device.Mfrc522;
using Iot.Device.Rfid;


        HC06Sender hc06 = new HC06Sender();

       

//configuraciones de RFID
var spiConnectionSettings = new SpiConnectionSettings(0, 0)
        {
            ClockFrequency = 5000000, // 5 MHz
            Mode = SpiMode.Mode0
        };

        // Inicialización del 1dispositivo SPI y GpioController
        using SpiDevice spiDevice = SpiDevice.Create(spiConnectionSettings);
        using GpioController gpioController = new GpioController();
        using var mfrc522 = new MfRc522(spiDevice, pinReset: 25, gpioController, shouldDispose: true);

        //Ajuste de ganancia para mejorar la lectura
        Data106kbpsTypeA card; // Objeto para almacenar los datos de la tarjeta

        while (true)
        {
   
            bool cardDetected = mfrc522.ListenToCardIso14443TypeA(out card, TimeSpan.FromMilliseconds(300));
    if (cardDetected)
    {

        string clave = BitConverter.ToString(card.NfcId);
        enviar(clave);
        Console.WriteLine($"UID: {clave}"); // Usa el campo adecuado para el UID
        Thread.Sleep(7000);
    }
   
            
            if (Console.KeyAvailable) break;
    
        }

 async Task enviar(string texto) {
     try
        {
        if (hc06.Connect())
        {
            Console.WriteLine("=== HC-06 Sender Demo ===");
            Console.WriteLine("Presiona 'q' para salir");



            // Enviar texto
            bool success = await hc06.SendTextAsync(texto);


            // Intentar leer respuesta
           // string response = hc06.ReadResponse(30000);
                        
                  // Pequeña pausa
                    await Task.Delay(100);   
                        
                    }

        else
        {
            Console.WriteLine("No se pudo conectar al HC-06");
        }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error en aplicación: {ex.Message}");
        }
        finally
        {
            hc06.Dispose();
        }
}








    
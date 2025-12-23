/*

⚠️ AVVISO IMPORTANTE / DISCLAIMER
   Questo programma è fornito esclusivamente a scopo educativo e didattico per lo studio delle comunicazioni di rete, dei socket TCP e dell’esecuzione di processi in ambiente controllato.
   ❗ NON DEVE ESSERE UTILIZZATO SU COMPUTER ESPOSTI A INTERNET
   ❗ NON DEVE ESSERE ESEGUITO SU SISTEMI DI PRODUZIONE
   ❗ NON DEVE ESSERE UTILIZZATO IN RETI PUBBLICHE O NON FIDATE
   Il software apre un listener TCP e permette l’esecuzione remota di comandi di sistema, il che rappresenta un gravissimo rischio di sicurezza se usato al di fuori di un ambiente di laboratorio isolato (ad esempio: macchina virtuale, rete locale privata, computer non connesso a Internet).
   L’autore declina ogni responsabilità per:
   * danni a sistemi o dati
   * accessi non autorizzati
   * compromissioni di sicurezza
   * utilizzi impropri o illegali del codice
   Chi utilizza questo programma se ne assume piena ed esclusiva responsabilità, impegnandosi a rispettare le leggi vigenti in materia di sicurezza informatica e utilizzo dei sistemi.
   👉 Usare solo in ambienti di test, offline o completamente isolati, per fini di apprendimento e sperimentazione.
   

 */

using System;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;

const int port = 1234;

TcpListener server = new(IPAddress.Any, port);
server.Start();
Console.WriteLine($"Server in ascolto sulla porta {port}...");

while (true)
{
    Console.WriteLine("In attesa di connessioni...");
    using TcpClient client = server.AcceptTcpClient();
    Console.WriteLine("Client connesso.");
    using NetworkStream stream = client.GetStream();
    using StreamReader reader = new StreamReader(stream);
    using StreamWriter writer = new StreamWriter(stream) { AutoFlush = true };
    
    while (true)
    {
        // Legge il comando inviato dal client
        string command = reader.ReadLine()?.Trim();
        if (string.IsNullOrEmpty(command))
            continue;

        Console.WriteLine($"Comando ricevuto: {command}");

        if (command.Equals("EXIT", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("Comando EXIT ricevuto. Chiudo la connessione.");
            break;
        }

        // Esegue il comando nella shell di Windows
        string output = ExecuteCommand(command);

        // Invia il risultato al client
        writer.WriteLine(output);
    }
}

static string ExecuteCommand(string command)
{
    try
    {
        ProcessStartInfo psi = new ProcessStartInfo
        {
            FileName = "cmd.exe",
            Arguments = $"/C {command}",
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        using (Process process = Process.Start(psi))
        {
            if (process == null)
                return "Errore: impossibile avviare il processo.";

            string output = process.StandardOutput.ReadToEnd();
            string error = process.StandardError.ReadToEnd();
            process.WaitForExit();

            return string.IsNullOrWhiteSpace(output) ? error : output;
        }
    }
    catch (Exception ex)
    {
        return $"Errore durante l'esecuzione del comando: {ex.Message}";
    }
}
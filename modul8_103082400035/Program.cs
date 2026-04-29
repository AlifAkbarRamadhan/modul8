using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace modul8_103082400035
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var config = BankTransferConfig.LoadConfig();

            if (config.lang == "en")
                Console.Write("Please insert the amount of money to transfer: ");
            else
                Console.Write("Masukkan jumlah uang yang akan di-transfer: ");

            int amount = int.Parse(Console.ReadLine());

            int fee = amount <= config.transfer.threshold
                ? config.transfer.low_fee
                : config.transfer.high_fee;

            int total = amount + fee;

            if (config.lang == "en")
            {
                Console.WriteLine($"Transfer fee = {fee}");
                Console.WriteLine($"Total amount = {total}");
            }
            else
            {
                Console.WriteLine($"Biaya transfer = {fee}");
                Console.WriteLine($"Total biaya = {total}");
            }

            Console.WriteLine(config.lang == "en"
                ? "Select transfer method:"
                : "Pilih metode transfer:");

            for (int i = 0; i < config.methods.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {config.methods[i]}");
            }

            Console.ReadLine();

            string confirmText = config.lang == "en"
                ? config.confirmation.en
                : config.confirmation.id;

            Console.Write(config.lang == "en"
                ? $"Please type \"{confirmText}\" to confirm the transaction: "
                : $"Ketik \"{confirmText}\" untuk mengkonfirmasi transaksi: ");

            string input = Console.ReadLine();

            if (input == confirmText)
            {
                Console.WriteLine(config.lang == "en"
                    ? "The transfer is completed"
                    : "Proses transfer berhasil");
            }
            else
            {
                Console.WriteLine(config.lang == "en"
                    ? "Transfer is cancelled"
                    : "Transfer dibatalkan");
            }
        }
    }
}

using System;

namespace ConsoleApp1
{
    internal class Card
    {
        public string CardNumber
        {
            get; set;
        }
        public string OwnerName 
        { 
            get; set; 
        }

        public int Cvc 
        {
            get; set;
        }
        public string ExpiryDate 
        { 
            get; set; 
        }

        public Card(string cardNumber, string ownerName, int cvc, string expiryDate)
        {
            if (cardNumber.Length != 16)
            {
                throw new ArgumentException("Номер картки повинен мiстити 16 цифр.");
            }

            if (string.IsNullOrWhiteSpace(ownerName))
            {
                throw new ArgumentNullException("ПIБ власника не може бути порожнiм.");
            }

            if (cvc < 100 || cvc > 999)
            {
                throw new ArgumentOutOfRangeException("CVC код повинен складатися з 3 цифр.");
            }

            CardNumber = cardNumber;
            OwnerName = ownerName;
            Cvc = cvc;
            ExpiryDate = expiryDate;
        }

        public void ShowInfo()
        {
            Console.WriteLine($"Картка: {CardNumber}, Власник: {OwnerName}, CVC: {Cvc}, Дiє до: {ExpiryDate}");
        }
    }
}
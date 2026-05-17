using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Services;
using System.Text;
using System.Threading.Tasks;

namespace Bank
{
    public class bankOrganiztion
    {
       
        public long AccountNumber;
        private decimal balance;
        public void bankdetails()
        {
            AccountNumber = 123456789101123;
            balance = 10000;
            Console.WriteLine("Account number :" + AccountNumber);
            Console.WriteLine("balance :" + balance);
        }
        public void savings()
        {

            Console.WriteLine("Enter savings amount :");
            decimal sa = decimal.Parse(Console.ReadLine());
            Console.WriteLine("savings amount is :" + sa);
            balance += sa;

            Console.WriteLine("available balance :"+balance);
        }
        public void withdrawl()
        {
          
            Console.WriteLine("Enter withdarwl amount :");
            decimal wd=decimal.Parse(Console.ReadLine());
            Console.WriteLine("Withdrawl amount is :" + wd);
            balance-= wd;
            Console.WriteLine("available balance :" + balance);
        }
    }
}

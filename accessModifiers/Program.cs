using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using product;
using Bank;
namespace accessModifiers
{
    internal class Program
    {
        static void Main(string[] args)
        {
            products pr = new products();
             int ret=pr.pid;
            Console.WriteLine("product id :"+ret);

           bankOrganiztion bk=new bankOrganiztion();
            bk.bankdetails();
            bk.savings();
            bk.withdrawl();
            
        }
    }
}

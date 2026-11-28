using ConsoleApp666.Contect;
using ConsoleApp666.Models;

//using ConsoleApp666.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using System.ComponentModel;
using System.Net;
using System.Threading.Channels;

namespace ConsoleApp666
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            using Addcontext dbcontext = new Addcontext();
            var Branc = new Branch()
            {
                Code = "la 1",
                Name = "ElDoki",
                Address = "ceter_Cairo",
                PhoneNumber = "012345678"
                //accounts = new List<Account>(),  
            };
            var mani = new Manager()
            {
                Email = "Nadeakk@all.com",
                FullName = "NaderAlAA",
                HireDate = new DateTime(2026, 7, 13),
                PhoneNumber = "4321922929"
            };

            var accou = new Account()
            {
                AccountType = "Purchases",
                CurrentBalance = 12000,
                opeing = new DateTime(2025, 4, 13)

            };

            if(!await  dbcontext.Managers.AnyAsync(x=>x.Id==mani.Id))
            {
                await dbcontext.Managers.AddAsync(mani);
                dbcontext.SaveChanges();
            }
            else { Console.WriteLine("this data exist "); }

            if (!await dbcontext.Branches.AnyAsync(x => x.ManagerId == mani.Id||x.Code==Branc.Code))
            {
                Branc.ManagerId = mani.Id;
                await dbcontext.Branches.AddAsync(Branc);
                dbcontext.SaveChanges();
            }
            if (!await dbcontext.Accountss.AnyAsync(x => x.BranchId == Branc.Code))
            {
                accou.BranchId = Branc.Code;
                await dbcontext.Accountss.AddAsync(accou);
                dbcontext.SaveChanges();
            }
            bool Run = true;
            for (int i = 0;  Run; i++)
            {
                Console.WriteLine("        Available option       ");
                Console.WriteLine("1- Add a new Customer ");
                Console.WriteLine("2- Open a new Account For a Customer ");
                Console.WriteLine("3- Update Account StatuS ");
                Console.WriteLine("4-Remove an Account From a Customer ");
                Console.WriteLine("5- List all Customers(With accounts )");
                Console.WriteLine("6-Exist");
                int.TryParse(Console.ReadLine(), out int re);
                int Entrtheselection = re;
                if (Entrtheselection >= 1 && Entrtheselection <= 6)
                {
                    switch (Entrtheselection)
                    {
                        case 1:
                            Console.WriteLine("1- Add a new Customer ");
                           
                            Console.WriteLine("Enter Name");
                            var FullNamee = Console.ReadLine() ??"invalid Name";
                            Console.WriteLine("Enter Email");
                            var Emaill = Console.ReadLine() ?? "Email invalid ";
                            Console.WriteLine("Enter PhoneNumber ");
                            var PhoneNumberr = Console.ReadLine() ?? "phone Number invalid";
                            Console.WriteLine("Enter Address ");
                            var Addresss = Console.ReadLine() ?? " Address invalid ";
                            Console.WriteLine("Enter CustomerType ");
                            var CustomerTypee = Console.ReadLine() ?? "Type uinvalid";
                            Console.WriteLine("Enter NationalId ");
                            var NationalIdd = Console.ReadLine() ?? "NationalId Invalid ";
                            Console.WriteLine("Enter Data Birth");
                            DateTime.TryParse(Console.ReadLine() , out DateTime result);
                            var DateOfBirth = result ;
                            var Addcustomer = new Customer()
                            {
                                FullName = FullNamee,
                                Email = Emaill,
                                PhoneNumber = PhoneNumberr,
                                Address = Addresss,
                                CustomerType = CustomerTypee,
                                NationalId = NationalIdd,
                                DateOfBirth = DateOfBirth
                            };
                            if (Addcustomer.FullName == null || Addcustomer.NationalId == null || Addcustomer.Address == null || Addcustomer.CustomerType == null ||
                                Addcustomer.Email == null || Addcustomer.PhoneNumber == null || Addcustomer.DateOfBirth == default)
                            {
                                Console.WriteLine("this data invalid");
                            }
                            else
                            {
                                await dbcontext.Customers.AddAsync(Addcustomer);
                                await dbcontext.SaveChangesAsync();
                            }
                            break;
                        case 2:
                            Console.WriteLine("2- Open a new Account For a Customer ");
                            Console.WriteLine("Enter Date");
                            if(! DateTime.TryParse(Console.ReadLine(), out DateTime ope))
                            {
                                Console.WriteLine("data invalid");
                            }
                            Console.WriteLine("Enter customer Id ");
                           if(! int.TryParse(Console.ReadLine() , out int customerba))
                            {
                                Console.WriteLine("this id is false");
                            }
                            Console.WriteLine("Enter Type account ");
                            var AccountTypee = Console.ReadLine() ?? "invalid AccountTypee";
                            Console.WriteLine("Enter opeing ");
                            var opeingg = ope;
                            Console.WriteLine("Enter CurrentBalancee ");
                            var CurrentBalancee = customerba;
                            var openNewaccount = new Account()
                            {
                                AccountType = AccountTypee,
                                opeing = opeingg,
                                CurrentBalance = CurrentBalancee
                            };
                            if (openNewaccount.AccountType == null || openNewaccount.opeing == default ||
                              openNewaccount.CurrentBalance >= 0)
                            {
                                Console.WriteLine("this data invalid");
                            }
                            else
                            {
                                await dbcontext.Accountss.AddAsync(openNewaccount);
                                await dbcontext.SaveChangesAsync();
                            }
                            break;
                        case 3:
                            Console.WriteLine("3- Update Account StatuS ");
                            var AccountStatuss = Console.ReadLine() ?? "invalid AccountStatuss";
                            //int.TryParse(Console.ReadLine()??"accountidinvalid", out int accid);
                         
                            var cuss = new CustomerAccount();
                            var accc = new CustomerAccount();
                            if (int.TryParse(Console.ReadLine(), out int cusid)&&
                                int.TryParse(Console.ReadLine() , out int accidd))
                            {
                                Console.WriteLine(cusid >cuss.AccountId?"smailNumber":"BigarNumber"??"Null");
                                Console.WriteLine(accidd > accc.AccountId ? "smailNumber" : "BigarNumber"??"Null");
                            }
                            else 
                            {
                                var updateaccount = new CustomerAccount()
                                {
                                    AccountStatus = AccountStatuss
                                };
                                if (updateaccount.AccountStatus != null)
                                {
                                    dbcontext.CustomerAccounts.Update(new CustomerAccount { AccountStatus = updateaccount.AccountStatus });
                                }
                                else { Console.WriteLine("this stuts is Null "); }
                            }
                            break;

                        case 4:
                            Console.WriteLine("Remve object .");
                            var cuss4 = new Customer();
                            var accc4 = new Account();
                            Console.WriteLine("Enter Customer Id ");
                            int.TryParse(Console.ReadLine() ?? "this Id Not exist", out int cu4);
                            Console.WriteLine("Enter acccountId ");
                            int.TryParse(Console.ReadLine()??"this Id Not exist", out int ac4);
                            int customer = cu4;
                            int accountsid = ac4;
                            var Deletaccount = dbcontext.Accountss.FirstOrDefault(x => x.AccountNumber == accountsid)?? default;

                            if (accountsid == accc4.AccountNumber && customer == cuss4.Id)
                            {
                                dbcontext.Accountss.Remove(Deletaccount);
                                await dbcontext.SaveChangesAsync();
                            }
                            else
                            {
                                Console.WriteLine("this id  invalid ");
                            }
                            break;

                        case 5:

                            var prescustomer = await dbcontext.Customers.Include(x => x.customerAccount).ThenInclude(s => s.account).ToListAsync();
                            foreach (var item in prescustomer)
                            {
                                Console.WriteLine($"this is id: {item.Id} _ this Name is : {item.FullName}");
                                if (item.customerAccount == null)
                                {
                                    Console.WriteLine("Not exist account .");
                                }
                                else
                                {
                                    foreach (var item1 in item.customerAccount)
                                    {
                                        Console.WriteLine($"account Number {item1.AccountId}");
                                    }
                                }


                            }
                            break;
                        case 6:
                            Console.WriteLine(" Exist .");
                            Run = false;
                            await dbcontext.DisposeAsync();
                            break;

                    }
                }
                else
                {
                    Console.WriteLine(" sorry this option invalid  try again .");
                }

                }
            } 
    }
}

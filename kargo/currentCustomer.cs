using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kargo
{
    public static class currentCustomer
    {
        public static int Id { get; set; }
        public static string Username { get; set; }
        public static string Email { get; set; }

        public static string Sifre { get; set; }
        public static string adres { get; set; }


        public static void Set(int id, string username, string email ,string sifre ,string Adres) 
        {
            Id = id;
            Username = username;
            Email = email;
            Sifre = sifre;
            adres = Adres;

        }

        public static void Clear()
        {
            Id = 0;
            Username = null;
            Email = null;
            Sifre = null;
            adres = null;
        }
    }
}
using SQLite;
using SQLiteNetExtensions.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace RujoiuMihaiLab7.Models
{
    public class Shop
    {
        [PrimaryKey, AutoIncrement]
        public int ID { get; set; }

        public string ShopName { get; set; }

        // Corecție: Address cu doi 'd'
        public string Address { get; set; }

        // Corecție: Adăugat [Ignore] pentru a nu încerca să creeze coloană în DB
        [Ignore]
        public string ShopDetails
        {
            get
            {
                return ShopName + " " + Address;
            }
        }

        // Corecție: Sintaxa List<T> și CascadeOperations
        [OneToMany(CascadeOperations = CascadeOperation.All)]
        public List<ShopList> ShopLists { get; set; }
    }
}

using System;
//using MySql.Data.MySqlClient;
using System.IO;

namespace RESISFRONT

    {
        /// <summary>
        /// Summary description for mycoon.
        /// </summary>
        public class mycoon
        {
            public string connname;



            public mycoon()
            {
                StreamReader re = File.OpenText("C:/Program Files/Fayda Resis/baglan.txt");
                connname = re.ReadLine();
                re.Close();
            }


        }

    }


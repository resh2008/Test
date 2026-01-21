using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;

namespace DteAffiliation.Helper
{
    public class PanSecurityHelper
    {
        public static byte[] ComputePanHash(string pan)
        {
            using (SHA256 sha = SHA256.Create())
            {
                return sha.ComputeHash(
                    Encoding.UTF8.GetBytes(pan.Trim().ToUpper())
                );
            }
        }

        public static string MaskPan(string pan)
        {
            // ABCDE1234F → ABCDE****F
            return pan.Substring(0, 5) + "****" + pan.Substring(9, 1);
        }
    }
}
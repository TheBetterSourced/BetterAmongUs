using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;

namespace BetterAmongUs.Modules
{
	// Token: 0x02000053 RID: 83
	
	
	internal class Encryptor
	{
		// Token: 0x060001A2 RID: 418 RVA: 0x0000DDF8 File Offset: 0x0000BFF8
		internal static string Encrypt(string input)
		{
			string result;
			using (Aes aes = Aes.Create())
			{
				aes.Key = Encryptor.Key;
				aes.IV = Encryptor.IV;
				using (MemoryStream memoryStream = new MemoryStream())
				{
					using (CryptoStream cryptoStream = new CryptoStream(memoryStream, aes.CreateEncryptor(), CryptoStreamMode.Write))
					{
						using (StreamWriter streamWriter = new StreamWriter(cryptoStream))
						{
							streamWriter.Write(input);
						}
						result = Convert.ToBase64String(memoryStream.ToArray());
					}
				}
			}
			return result;
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x0000DED0 File Offset: 0x0000C0D0
		internal static string Decrypt(string input)
		{
			string result;
			using (Aes aes = Aes.Create())
			{
				aes.Key = Encryptor.Key;
				aes.IV = Encryptor.IV;
				using (MemoryStream memoryStream = new MemoryStream(Convert.FromBase64String(input)))
				{
					using (CryptoStream cryptoStream = new CryptoStream(memoryStream, aes.CreateDecryptor(), CryptoStreamMode.Read))
					{
						using (StreamReader streamReader = new StreamReader(cryptoStream))
						{
							result = streamReader.ReadToEnd();
						}
					}
				}
			}
			return result;
		}

		// Token: 0x040000E6 RID: 230
		private static readonly byte[] Key = Encoding.UTF8.GetBytes("0123456789ABCDEF0123456789ABCDEF");

		// Token: 0x040000E7 RID: 231
		private static readonly byte[] IV = Encoding.UTF8.GetBytes("ABCDEF0123456789");
	}
}

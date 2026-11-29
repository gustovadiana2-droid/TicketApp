using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TicketApp
{
	internal class CaesarCipher
	{
		private const int Shift = 3;

		private const string RussianAlphabet = "абвгдеёжзийклмнопрстуфхцчшщъыьэюя";
		private const string RussianAlphabetUpper = "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ";
		private const string EnglishAlphabet = "abcdefghijklmnopqrstuvwxyz";
		private const string EnglishAlphabetUpper = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

		public static string Encrypt(string input)
		{
			if (string.IsNullOrEmpty(input)) return input;
			return ProcessText(input, Shift);
		}

		public static string Decrypt(string input)
		{
			if (string.IsNullOrEmpty(input)) return input;
			return ProcessText(input, -Shift);
		}

		private static string ProcessText(string text, int shift)
		{
			StringBuilder result = new StringBuilder();

			foreach (char c in text)
			{
				if (RussianAlphabet.Contains(c.ToString().ToLower()))
				{
					result.Append(ShiftChar(c, shift, RussianAlphabet, RussianAlphabetUpper));
				}
				else if (EnglishAlphabet.Contains(c.ToString().ToLower()))
				{
					result.Append(ShiftChar(c, shift, EnglishAlphabet, EnglishAlphabetUpper));
				}
				else
				{
					result.Append(c);
				}
			}
			return result.ToString();
		}

		private static char ShiftChar(char c, int shift, string lowerAlphabet, string upperAlphabet)
		{
			bool isUpper = char.IsUpper(c);
			string alphabet = isUpper ? upperAlphabet : lowerAlphabet;

			int index = alphabet.IndexOf(c);
			if (index == -1) return c;

			int newIndex = (index + shift) % alphabet.Length;
			if (newIndex < 0) newIndex += alphabet.Length; 

			return alphabet[newIndex];
		}
	}
}

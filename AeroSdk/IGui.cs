using System;
using System.Drawing;
using System.Text;

namespace AeroChat
{
	public interface IGui
	{
		void LogMessage(string message);
		void LogMessageWithColor(string message, System.Drawing.Color color);
		void LogMessageWithColorAndTimestamp(string message, System.Drawing.Color color);

		void EnterInputMessage(string message);
		void ClearInputText();
		void ClearLogMessage();
		void CloseWindow();
	}
	public class ConsoleGui : IGui
	{
		// Used to simulate log text buffer
		private readonly StringBuilder _log = new StringBuilder();

		// Simple helper to convert System.Drawing.Color → ConsoleColor
		private ConsoleColor MapColor(Color color)
		{
			if (color == Color.Red) return ConsoleColor.Red;
			if (color == Color.Green) return ConsoleColor.Green;
			if (color == Color.Yellow) return ConsoleColor.Yellow;
			if (color == Color.Blue) return ConsoleColor.Blue;
			if (color == Color.Cyan) return ConsoleColor.Cyan;
			if (color == Color.Magenta) return ConsoleColor.Magenta;

			return ConsoleColor.White;
		}

		// -----------------------------------------
		//   EXACT IMPLEMENTATION OF YOUR OLD API
		// -----------------------------------------

		public void LogMessage(string message)
		{
			Console.ForegroundColor = ConsoleColor.White;
			Console.WriteLine(message);
			Console.ResetColor();

			_log.AppendLine(message);
		}

		public void LogMessageWithColor(string message, Color color)
		{
			Console.ForegroundColor = MapColor(color);
			Console.WriteLine(message);
			Console.ResetColor();

			_log.AppendLine(message);
		}

		public void LogMessageWithColorAndTimestamp(string message, Color color)
		{
			Console.ForegroundColor = MapColor(color);
			Console.WriteLine($"[{DateTime.Now}] {message}");
			Console.ResetColor();

			_log.AppendLine($"[{DateTime.Now}] {message}");
		}

		public void EnterInputMessage(string message)
		{
			// In UI version this was going to a TextBox.
			// In console version, we just echo it.
			Console.ForegroundColor = ConsoleColor.Cyan;
			Console.WriteLine($"INPUT >> {message}");
			Console.ResetColor();
		}

		public void ClearInputText()
		{
			// No input textbox in console → do nothing
			// (kept empty intentionally)
		}

		public void ClearLogMessage()
		{
			Console.Clear();
			_log.Clear();
		}

		public void CloseWindow()
		{
			// In API / Console, we do not close anything
			// If you want auto-eliminate, uncomment:
			// Environment.Exit(0);
		}
	}
}

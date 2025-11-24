using InspireToStart.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace InspireToStart.Services
{
    public class QuoteService
    {
        private readonly string QuotesFileName = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "quotes.json");
        private List<Quote> _quotes = new();
        private readonly Random _random = new();

        public QuoteService()
        {
            LoadQuotes();
        }

        private void LoadQuotes()
        {
            if (File.Exists(QuotesFileName))
            {
                try
                {
                    string json = File.ReadAllText(QuotesFileName);
                    _quotes = JsonSerializer.Deserialize<List<Quote>>(json) ?? new List<Quote>();
                }
                catch
                {
                    // Fallback if file is corrupt
                    _quotes = GetDefaultQuotes();
                }
            }
            
            if (!_quotes.Any())
            {
                _quotes = GetDefaultQuotes();
                SaveQuotes();
            }
        }

        public void SaveQuotes()
        {
            try
            {
                string json = JsonSerializer.Serialize(_quotes, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(QuotesFileName, json);
            }
            catch (Exception ex)
            {
                // Handle or log error
                System.Diagnostics.Debug.WriteLine($"Error saving quotes: {ex.Message}");
            }
        }

        public List<Quote> GetAllQuotes()
        {
            return _quotes;
        }

        public void AddQuote(Quote quote)
        {
            _quotes.Add(quote);
            SaveQuotes();
        }

        public void RemoveQuote(Quote quote)
        {
            _quotes.Remove(quote);
            SaveQuotes();
        }

        public Quote GetRandomQuote()
        {
            if (!_quotes.Any()) return new Quote { Text = "No quotes available.", Author = "System" };
            int index = _random.Next(_quotes.Count);
            return _quotes[index];
        }

        private List<Quote> GetDefaultQuotes()
        {
            return new List<Quote>
            {
                new Quote { Text = "The best way to predict the future is to create it.", Author = "Peter Drucker" },
                new Quote { Text = "You are never too old to set another goal or to dream a new dream.", Author = "C.S. Lewis" },
                new Quote { Text = "Believe you can and you're halfway there.", Author = "Theodore Roosevelt" },
                new Quote { Text = "Act as if what you do makes a difference. It does.", Author = "William James" },
                new Quote { Text = "Success is not final, failure is not fatal: it is the courage to continue that counts.", Author = "Winston Churchill" }
            };
        }
    }
}

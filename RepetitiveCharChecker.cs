using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RepetitiveCharChecker
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("╔══════════════════════════════════════════╗");
            Console.WriteLine("║   Repetitive Character Checker - .NET    ║");
            Console.WriteLine("╚══════════════════════════════════════════╝\n");

            while (true)
            {
                Console.Write("Enter a string (or 'exit' to quit): ");
                string input = Console.ReadLine();

                if (string.IsNullOrEmpty(input))
                {
                    Console.WriteLine("⚠  Input cannot be empty. Please try again.\n");
                    continue;
                }

                if (input.Equals("exit", StringComparison.OrdinalIgnoreCase))
                    break;

                Console.WriteLine();
                CheckRepetitiveCharacters(input);
                Console.WriteLine(new string('─', 50) + "\n");
            }

            Console.WriteLine("Goodbye!");
        }

        static void CheckRepetitiveCharacters(string input)
        {
            // ── 1. Character Frequency ────────────────────────────────
            Console.WriteLine("📊  Character Frequency Count:");
            var frequency = new Dictionary<char, int>(StringComparer.OrdinalIgnoreCase);

            foreach (char c in input)
            {
                char key = char.ToLower(c);
                frequency[key] = frequency.TryGetValue(key, out int count) ? count + 1 : 1;
            }

            var repeated = frequency.Where(kvp => kvp.Value > 1)
                                    .OrderByDescending(kvp => kvp.Value)
                                    .ToList();

            if (repeated.Count == 0)
            {
                Console.WriteLine("   ✅  No repetitive characters found. All characters are unique!\n");
            }
            else
            {
                Console.WriteLine($"   Found {repeated.Count} repetitive character(s):\n");
                foreach (var kvp in repeated)
                {
                    string bar = new string('█', kvp.Value);
                    Console.WriteLine($"   '{kvp.Key}' → appears {kvp.Value} times  {bar}");
                }
            }

            Console.WriteLine();

            // ── 2. Consecutive Repeats ────────────────────────────────
            Console.WriteLine("🔁  Consecutive Repeated Characters:");
            var consecutiveGroups = FindConsecutiveRepeats(input);

            if (consecutiveGroups.Count == 0)
            {
                Console.WriteLine("   ✅  No consecutive repetitions found.\n");
            }
            else
            {
                foreach (var group in consecutiveGroups)
                {
                    Console.WriteLine($"   '{group.Char}' repeated {group.Count} times at index {group.StartIndex}  →  \"{group.Segment}\"");
                }
                Console.WriteLine();
            }

            // ── 3. Most & Least Frequent ──────────────────────────────
            Console.WriteLine("📈  Statistics:");
            if (frequency.Count > 0)
            {
                var mostFrequent  = frequency.OrderByDescending(k => k.Value).First();
                var leastFrequent = frequency.OrderBy(k => k.Value).First();
                int uniqueCount   = frequency.Count(k => k.Value == 1);

                Console.WriteLine($"   Most frequent  : '{mostFrequent.Key}' ({mostFrequent.Value} times)");
                Console.WriteLine($"   Least frequent : '{leastFrequent.Key}' ({leastFrequent.Value} time(s))");
                Console.WriteLine($"   Unique chars   : {uniqueCount}");
                Console.WriteLine($"   Total chars    : {input.Length} (distinct: {frequency.Count})");

                // ── 4. Duplicate-free version ──────────────────────────
                string deduped = new string(input.ToLower()
                                                 .Distinct()
                                                 .ToArray());
                Console.WriteLine($"   Duplicates removed : \"{deduped}\"");
            }

            Console.WriteLine();

            // ── 5. Highlight repeated characters inline ───────────────
            Console.WriteLine("🔍  Inline Highlight (repeated chars in [brackets]):");
            Console.Write("   ");
            foreach (char c in input)
            {
                if (frequency.TryGetValue(char.ToLower(c), out int cnt) && cnt > 1)
                    Console.Write($"[{c}]");
                else
                    Console.Write(c);
            }
            Console.WriteLine("\n");
        }

        // ── Helper: Find consecutive character runs of length >= 2 ────
        static List<ConsecutiveGroup> FindConsecutiveRepeats(string input)
        {
            var result = new List<ConsecutiveGroup>();
            if (string.IsNullOrEmpty(input)) return result;

            int i = 0;
            while (i < input.Length)
            {
                int j = i;
                while (j < input.Length &&
                       char.ToLower(input[j]) == char.ToLower(input[i]))
                    j++;

                int runLength = j - i;
                if (runLength >= 2)
                {
                    result.Add(new ConsecutiveGroup
                    {
                        Char       = char.ToLower(input[i]),
                        Count      = runLength,
                        StartIndex = i,
                        Segment    = input.Substring(i, runLength)
                    });
                }
                i = j;
            }

            return result;
        }
    }

    record ConsecutiveGroup
    {
        public char   Char       { get; init; }
        public int    Count      { get; init; }
        public int    StartIndex { get; init; }
        public string Segment    { get; init; }
    }
}

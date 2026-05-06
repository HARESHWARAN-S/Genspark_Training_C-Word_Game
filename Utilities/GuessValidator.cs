using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WordGame.Exceptions;

namespace WordGame.Utilities
{
public class GuessValidator
{
    public void Validate(string input, List<string> previous)
    {
        if (string.IsNullOrWhiteSpace(input))
            throw new InvalidGuessException("Input cannot be empty");

        if (input.Length != 5)
            throw new InvalidGuessException("Enter exaclty 5 characters");

        if (!input.All(char.IsLetter))
            throw new InvalidGuessException("Only alphabets allowed");

        if (previous.Contains(input.ToUpper()))
            throw new InvalidGuessException("Duplicate guess");
    }
}
}
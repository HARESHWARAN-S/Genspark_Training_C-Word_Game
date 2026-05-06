using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WordGame.Utilities
{
class FeedbackGenerator
{
public string Feedback(string word, string guess)
{
    word = word.ToUpper();
    guess = guess.ToUpper();

    char[] result = new char[5];
    char[] wordChars = word.ToCharArray();

    
    for (int i = 0; i < 5; i++)
    {
        if (guess[i] == wordChars[i])
        {
            result[i] = 'G';
            wordChars[i] = '*'; 
        }
    }

    
    for (int i = 0; i < 5; i++)
    {
        if (result[i] == 'G') continue;

        int index = Array.IndexOf(wordChars, guess[i]);
        if (index != -1)
        {
            result[i] = 'Y';
            wordChars[index] = '*'; 
        }
        else
        {
            result[i] = 'X';
        }
    }

    return new string(result);
}
}
}
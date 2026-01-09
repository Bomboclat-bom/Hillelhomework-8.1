char[] word = { 'b', 'i', 'c', 'y', 'c', 'l', 'e' };
int attempts = 6;

char[] guessedLetters = new char[word.Length];
int guessedCount = 0;

int uniqueLetters = 0;
for (int i = 0; i < word.Length; i++)
{
    bool isUnique = true;
    for (int j = 0; j < i; j++)
    {
        if (word[i] == word[j])
        {
            isUnique = false;
            break;
        }
    }
    if (isUnique)
        uniqueLetters++;
}

Console.WriteLine("Try to guess the encrypted word");
Console.WriteLine("Number of letters in the word: " + word.Length);
Console.WriteLine("Number of possible wrong attempts: " + attempts);

while (attempts > 0)
{
    Console.Write("Enter your letter: ");
    char input = Console.ReadLine()[0];
    bool found = false;

    for (int i = 0; i < word.Length; i++)
    {
        if (word[i] == input)
        {
            if (!found)
            {
                Console.Write("This letter exists! Position(s): ");
            }

            Console.Write((i + 1) + " ");
            found = true;
        }
    }

    if (!found)
    {
        attempts--;
        Console.WriteLine("No such letter! Attempts left: " + attempts);
    }
    else
    {
        Console.WriteLine();

        bool alreadyGuessed = false;
        for (int i = 0; i < guessedCount; i++)
        {
            if (guessedLetters[i] == input)
            {
                alreadyGuessed = true;
                break;
            }
        }

        if (!alreadyGuessed)
        {
            guessedLetters[guessedCount] = input;
            guessedCount++;
        }
    }

    if (guessedCount == uniqueLetters)
    {
        Console.WriteLine("Congratulations, you guessed the word!");
        Console.WriteLine("Encrypted word: " + new string(word));
        Console.WriteLine("Thank you for playing.");
        return;
    }
}

Console.WriteLine("Game over!");
Console.WriteLine("The word was: " + new string(word));
    

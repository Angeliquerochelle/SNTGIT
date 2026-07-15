using System.Security.Cryptography;

namespace SCC_SNAP_Track;

public static class PasswordGenerator
{
    private const string UpperChars = "ABCDEFGHJKLMNPQRSTUVWXYZ";
    private const string LowerChars = "abcdefghijkmnopqrstuvwxyz";
    private const string DigitChars = "23456789";
    private const string SymbolChars = "!@#$%&*";
    private const string AllChars = UpperChars + LowerChars + DigitChars + SymbolChars;

    /// <summary>
    /// Generates a cryptographically random password that is guaranteed to
    /// satisfy the app's Identity password policy (RequireDigit = true,
    /// RequiredLength = 6). Previously, characters were picked purely at
    /// random from a mixed pool, which meant there was a real (not
    /// astronomically small) chance of generating a password with zero
    /// digits — causing CreateAsync to fail with "Passwords must have at
    /// least one digit" on account creation. This version explicitly
    /// forces at least one digit into the result, then shuffles so its
    /// position isn't predictable.
    /// </summary>
    public static string Generate(int length = 12)
    {
        if (length < 4)
            throw new ArgumentOutOfRangeException(nameof(length), "Password length must be at least 4.");

        var result = new char[length];

        // Guarantee at least one digit (required by Identity policy).
        result[0] = DigitChars[RandomNumberGenerator.GetInt32(DigitChars.Length)];

        // Fill the rest from the full mixed pool.
        for (var i = 1; i < length; i++)
        {
            result[i] = AllChars[RandomNumberGenerator.GetInt32(AllChars.Length)];
        }

        // Shuffle so the guaranteed digit isn't always at index 0
        // (Fisher-Yates using a CSPRNG).
        for (var i = result.Length - 1; i > 0; i--)
        {
            var j = RandomNumberGenerator.GetInt32(i + 1);
            (result[i], result[j]) = (result[j], result[i]);
        }

        return new string(result);
    }
}
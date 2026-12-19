using PKGEditorRemastered.Helpers;

namespace PKGEditorRemastered.Helpers.Randomness;

/// <summary>
/// A class that provides a pseudorandom number generator based on the Mersenne Twister algorithm.
/// </summary>
/// <remarks>
/// This implementation is designed to produce high-quality pseudorandom numbers with a long period
/// and good statistical properties.
/// The generator can be initialized with a single seed or an array of seed values. Its output is
/// deterministic for a given seed and is not suitable for cryptographic use.
/// </remarks>
public class MersenneTwister
{

    #region Constants

    /// <summary>
    /// Defines the number of state elements used by the Mersenne Twister.
    /// </summary>
    public const int N = 624;

    /// <summary>
    /// The state-array offset used in the Mersenne Twister twist operation.
    /// </summary>
    private const uint M = 397;

    /// <summary>
    /// The default seed value for initializing the Mersenne Twister generator.
    /// </summary>
    private const uint DEFAULT_SEED = 0x12BD6AA;

    /// <summary>
    /// Represents the 32-bit matrix multiplier used by the Mersenne Twister algorithm.
    /// </summary>
    private const uint MATRIX_A = 0x9908b0df;

    /// <summary>
    /// Masks the most significant bit of a 32-bit unsigned integer.
    /// </summary>
    private const uint UPPER_MASK = Constants.HEX_80000000;

    /// <summary>
    /// Specifies the mask that clears the most significant bit of a 32-bit unsigned integer.
    /// </summary>
    private const uint LOWER_MASK = 0x7fffffff;

    /// <summary>
    /// Specifies the first constant used by the Mersenne Twister initialization algorithm, used to generate
    /// pseudorandom numbers.
    /// </summary>
    private const uint CONSTANT_1 = 0x6C078965;

    /// <summary>
    /// The multiplier used to generate pseudorandom numbers.
    /// </summary>
    private const uint CONSTANT_2 = 0x19660D;

    /// <summary>
    /// A 32-bit unsigned constant with the value 0x5D588B65 used to initialize the state vector of the
    /// Mersenne Twister algorithm.
    /// </summary>
    private const uint CONSTANT_3 = 0x5D588B65;

    /// <summary>
    /// The fourth 32-bit constant used in the Mersenne Twister algorithm to improve the statistical properties
    /// of the generated pseudorandom numbers.
    /// </summary>
    private const uint CONSTANT_4 = 0x9d2c5680;

    /// <summary>
    /// Defines the unsigned 32-bit constant value used in the Mersenne Twister algorithm to improve
    /// the statistical properties of the generated pseudorandom numbers.
    /// </summary>
    private const uint CONSTANT_5 = 0xefc60000;

    #endregion Constants

    #region Fields

    /// <summary>
    /// The state array used by the Mersenne Twister pseudorandom number generator.
    /// </summary>
    public uint[] mt = new uint[N];

    /// <summary>
    /// The current MT index.
    /// </summary>
    private uint mti = 0;

    #endregion Fields

    #region Constructors

    /// <summary>
    /// Constructor that initializes the Mersenne Twister with a single seed value. This constructor sets up the
    /// internal state of the generator based on the provided seed, allowing for reproducible sequences of
    /// pseudorandom numbers. The seed is used to initialize the state vector, which is then used to generate
    /// random numbers.
    /// </summary>
    /// <param name="seed">Initial Seed</param>
    public MersenneTwister(uint seed = DEFAULT_SEED)
    {
        mt[0] = seed;

        // Initialize the rest of the state vector with a linear congruential generator that uses the previous
        // state value to generate the next one. This is a common technique for initializing PRNGs.
        for (mti = 1; mti < N; mti++)
        {
            // The formula used here is a specific linear congruential generator that is known to produce
            // good results for initializing the Mersenne Twister state vector.
            mt[mti] = mti + CONSTANT_1 * (mt[mti - 1] ^ (mt[mti - 1] >> 30));
        }
    }

    /// <summary>
    /// Overloaded constructor that initializes the Mersenne Twister with an array of seed values. This allows for
    /// more complex seeding than a single integer. The seed values are mixed into the state vector using a linear
    /// congruential generator, which is a common technique for initializing PRNGs with an array of seed values.
    /// </summary>
    /// <param name="seed">Initial Seed Array</param>
    public MersenneTwister(uint[] seed) : this(DEFAULT_SEED)
    {
        uint stateIdx = 1;
        uint seedIdx = 0;

        // Initialize the state vector with the provided seed array. This allows for more complex seeding
        // than a single integer. This is done by mixing the seed values into the state vector using a linear
        // congruential generator. This is a common technique for initializing PRNGs with an array of seed values.
        for (int length = Math.Max(N, seed.Length); length > 0; length--)
        {
            // Mix the seed values into the state vector using a linear congruential generator.
            mt[stateIdx] = (mt[stateIdx] ^ ((mt[stateIdx - 1] ^ (mt[stateIdx - 1] >> 30)) * CONSTANT_2))
                + seed[seedIdx]
                + seedIdx;

            stateIdx++;

            seedIdx++;

            // Wrap around the state index if it exceeds the size of the state vector.
            if (stateIdx >= N)
            {
                mt[0] = mt[N - 1];
                stateIdx = 1;
            }

            // Wrap around the seed index if it exceeds the size of the seed array.
            if (seedIdx >= seed.Length)
            {
                seedIdx = 0;
            }
        }

        // Further mix the state vector to ensure that all bits are well-initialized. This is done by applying
        // a linear congruential generator to the state vector without using the seed values. This helps to
        // ensure that the state vector is well-initialized and that the PRNG will produce good results.
        for (int length = 0; length < N - 1; length++)
        {
            // Mix the state vector using a linear congruential generator without using the seed values.
            mt[stateIdx] = (mt[stateIdx] ^ ((mt[stateIdx - 1] ^ (mt[stateIdx - 1] >> 30)) * CONSTANT_3)) - stateIdx;

            stateIdx++;

            // Wrap around the state index if it exceeds the size of the state vector.
            if (stateIdx >= N)
            {
                mt[0] = mt[N - 1];
                stateIdx = 1;
            }
        }

        // This is a common technique for initializing PRNGs to ensure that the state vector is not all zeros,
        // which would result in a degenerate PRNG that produces only zeros.
        mt[0] = 1u << 31;
    }

    #endregion Constructors

    #region Public Methods

    /// <summary>
    /// Generates the next pseudorandom 32-bit unsigned integer.
    /// </summary>
    /// <returns>The next pseudorandom 32-bit unsigned integer.</returns>
    public uint Int32()
    {
        // The mag01 array is used to store the values that will be used in the tempering process. The first
        // element is 0, and the second element is MATRIX_A. This allows for a quick lookup of the appropriate
        // value based on the least significant bit of y.
        uint[] mag01 = [0, MATRIX_A];

        uint y;

        // If the state vector has been fully consumed, generate a new batch of N random numbers. This is done by
        // applying a linear transformation to the state vector. This is a common technique for generating
        // random numbers in batches to improve performance.
        if (mti >= N)
        {
            // Generate N words all at once.
            uint kk;

            // The first loop generates the first N-M random numbers by applying a linear transformation to the
            // state vector.
            for (kk = 0; kk < N - M; kk++)
            {
                // The y variable is used to store the value that will be used in the tempering process. It is
                // computed by combining the upper bits of the current state value with the lower bits of the next
                // state value.
                y = (mt[kk] & UPPER_MASK) | (mt[kk + 1] & LOWER_MASK);

                // The new state value is computed by applying a linear transformation to the current state value
                // and the value of y. The mag01 array is used to determine whether to apply MATRIX_A based on the
                // least significant bit of y.
                mt[kk] = mt[kk + M] ^ ((y >> 1) & Mask(31)) ^ mag01[y & 1];
            }

            // The second loop generates the remaining M random numbers by applying a linear transformation to the
            // state vector. This loop handles the wrap-around case where the state vector is treated as circular.
            for (; kk < N - 1; kk++)
            {
                // The y variable is used to store the value that will be used in the tempering process. It is
                // computed by combining the upper bits of the current state value with the lower bits of the next
                // state value.
                y = (mt[kk] & UPPER_MASK) | (mt[kk + 1] & LOWER_MASK);

                // The new state value is computed by applying a linear transformation to the current state value
                // and the value of y. The mag01 array is used to determine whether to apply MATRIX_A based on the
                // least significant bit of y.
                mt[kk] = mt[kk + M - N] ^ ((y >> 1) & Mask(31)) ^ mag01[y & 1];
            }

            // The final step handles the last element of the state vector, which requires special treatment due to
            // the wrap-around nature of the state vector.
            y = (mt[N - 1] & UPPER_MASK) | (mt[0] & LOWER_MASK);

            // The new state value is computed by applying a linear transformation to the last state value and the
            // value of y. The mag01 array is used to determine whether to apply MATRIX_A based on the least
            // significant bit of y.
            mt[N - 1] = mt[M - 1] ^ ((y >> 1) & Mask(31)) ^ mag01[y & 1];

            mti = 0;
        }

        y = mt[mti++];

        // Tempering process to improve the statistical properties of the output. This is a common technique used in
        // PRNGs to ensure that the output has better randomness characteristics. The specific constants used in the
        // tempering process are chosen based on empirical testing to produce good results. The tempering process
        // involves a series of bitwise operations that mix the bits of y to produce a more uniformly distributed
        // output. This is important for ensuring that the PRNG produces high-quality random numbers that are suitable
        // for a wide range of applications.
        y ^= (y >> 11) & Mask(21);
        y ^= (y << 7) & CONSTANT_4;
        y ^= (y << 15) & CONSTANT_5;
        y ^= (y >> 18) & Mask(14);

        return y;
    }

    /// <summary>
    /// Generates a random 31-bit unsigned integer.
    /// </summary>
    /// <returns>A random integer in the range from 0 through 2,147,483,647.</returns>
    public uint Int31() 
    {
        // Int31 generates a random 31-bit integer by masking off the most significant bit returned by Int32.
        return Int32() & Mask(31);
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Creates a bit mask containing the specified number of low-order bits.
    /// </summary>
    /// <param name="val">The number of low-order bits to set.</param>
    /// <returns>A <see cref="T:System.UInt32"/> containing the generated bit mask.</returns>
    private static uint Mask(int val)
    {
        // The Mask method generates a bitmask with the specified number of low-order bits set to 1.
        return ~((~Constants.UINT32_ZERO) << val);
    }

    /// <summary>
    /// Calculates two raised to the specified exponent.
    /// </summary>
    /// <param name="val">The exponent.</param>
    /// <returns>The value of two raised to <paramref name="val" />.</returns>
    private static uint TwoToThe(int val)
    {
        // The TwoToThe method calculates 2 raised to the power of val by left-shifting 1 by val positions.
        return 1u << val;
    }

    #endregion Private Methods

}

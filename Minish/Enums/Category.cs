namespace Minish.Enums
{
    // Əsas Departamentlər
    public enum MainCategory
    {
        Fiction = 1,
        NonFiction,
        ChildrensBooks,
        RareBooks
    }

    // Alt Kateqoriyalar
    public enum SubCategory
    {
        // Fiction
        Fantasy = 1,
        Romance,
        Adventure,
        CrimeAndMystery,

        // Non-Fiction
        Biography,
        History,
        Technology,
        BusinessAndFinance,

        // Children's
        ChildrensFiction,
        ActivityBooks,

        // Rare Books
        FirstEditions,
        SignedCopies
    }
}
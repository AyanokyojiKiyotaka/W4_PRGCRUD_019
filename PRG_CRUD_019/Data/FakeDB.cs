using System.Collections.Generic;

namespace PRG_CRUD_019.Models
{
    public static class FakeDB
    {
        public static List<Kategori> Kategoris { get; set; } = new List<Kategori>();
        public static List<Budget> Budgets { get; set; } = new List<Budget>();
    }
}
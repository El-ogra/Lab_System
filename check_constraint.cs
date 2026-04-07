using System;
using Npgsql;

class Program {
    static void Main() {
        string connString = "Host=localhost;Port=5432;Database=LabSystem;Username=postgres;Password=ogra";
        using var conn = new NpgsqlConnection(connString);
        conn.Open();
        using var cmd = new NpgsqlCommand("SELECT pg_get_constraintdef(oid) FROM pg_constraint WHERE conname = 'patients_age_unit_check';", conn);
        var def = cmd.ExecuteScalar();
        Console.WriteLine("Constraint Definition: " + def);
    }
}

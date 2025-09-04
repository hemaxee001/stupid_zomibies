using System.Data;
using UnityEngine;

public class LecDatabaseHelper : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //CreateAndOpenDatabase();
    }


    //private IDbConnection CreateAndOpenDatabase() // 3
    //{
    //    // Open a connection to the database.
    //    string dbUri = "URI=file:Lecture.sqlite"; // 4
    //    IDbConnection dbConnection = new SqliteConnection(dbUri); // 5
    //    dbConnection.Open(); // 6

    //    print(dbConnection.State == ConnectionState.Open);

    //    // Create a table for the hit count in the database if it does not exist yet.
    //    IDbCommand dbCommandCreateTable = dbConnection.CreateCommand(); // 6
    //    dbCommandCreateTable.CommandText = "create table player (id integer primary key autoincrement, name text, score int)"; // 7
    //    dbCommandCreateTable.ExecuteReader(); // 8
    //    return dbConnection;
    //}

}

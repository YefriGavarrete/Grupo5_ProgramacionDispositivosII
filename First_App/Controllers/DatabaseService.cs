using System;
using System.Collections.Generic;
using System.Text;
using SQLite;
using First_App.Models;
namespace First_App.Controllers
{
    internal class DatabaseService
    {
        public SQLiteAsyncConnection _connection;
        

        public async Task Init()
        {
            if (_connection == null)
            {
                string dbPath = Path.Combine(FileSystem.AppDataDirectory, "DBPersons.db3");
                _connection = new SQLiteAsyncConnection(dbPath);
                await _connection.CreateTableAsync<Personas>();
            }
            else
            {
                return;
            }
        }


        //Crud
        public async Task<int> InsertPersons(Models.Personas personas)
        {
            await Init();
            return await _connection.InsertAsync(personas);
        }

        public async Task<List<Models.Personas>> ObtenerLista()
        {

            await Init();
            return await _connection.Table<Models.Personas>().ToListAsync();
        }

        //
        public async Task<int> UpdatePersons(Personas persons)
        {
            await Init();
            return await _connection.UpdateAsync(persons);
        }

        public async Task<int> DeletePersons(Personas persons)
        {
            await Init();
            return await _connection.DeleteAsync(persons);
        }




    }
}

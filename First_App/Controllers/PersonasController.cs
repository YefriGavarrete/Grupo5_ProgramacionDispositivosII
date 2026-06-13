using System;
using System.Collections.Generic;
using System.Text;

namespace First_App.Controllers
{
     public class PersonasController
    {


        private readonly DatabaseService databaseService ;


        public PersonasController() { 
            databaseService = new DatabaseService();
        }

        public async Task GuardarPersonas(Models.Personas personas)
        {
            await databaseService.InsertPersons(personas);
        }


        public async Task<List<Models.Personas>> ObtenerPersonas()
        {
            return await databaseService.ObtenerLista();
        }

        public async Task ActualizarPersonas(Models.Personas personas)
        {
            await databaseService.UpdatePersons(personas);

        }
        public async Task EliminarPersonas(Models.Personas personas)
        {
            await databaseService.DeletePersons(personas);

        }



    }
}

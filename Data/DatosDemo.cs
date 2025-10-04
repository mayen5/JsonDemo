using JsonDemo.Models;

namespace JsonDemo.Data
{
    /// <summary>
    /// Clase que proporciona datos de demostración para el proyecto
    /// </summary>
    public static class DatosDemo
    {
        /// <summary>
        /// Obtiene una lista de personas de ejemplo para demostración
        /// </summary>
        /// <returns>Lista de personas de ejemplo</returns>
        public static List<Persona> ObtenerPersonasEjemplo()
        {
            return new List<Persona>
            {
                new Persona
                {
                    Id = 1,
                    Nombre = "Kim",
                    Apellido = "Kardashian",
                    Edad = 43,
                    Email = "kim.kardashian@email.com",
                    FechaRegistro = DateTime.Now.AddDays(-10),
                    Activo = true,
                    Telefonos = new List<string> { "555-0001", "555-0002" },
                    Ubicacion = CrearUbicacionLosAngeles(),
                    InformacionProfesional = new InformacionProfesional
                    {
                        Cargo = "CEO & Entrepreneur",
                        Empresa = "SKIMS & KKW Beauty",
                        Industria = "Fashion & Beauty",
                        SalarioAnual = 1800000000m,
                        AnosExperiencia = 15,
                        Habilidades = new List<string> { "Marketing", "Brand Management", "Social Media", "Business Development" },
                        FechaInicioTrabajo = DateTime.Now.AddYears(-8),
                        TrabajoRemoto = false,
                        Educacion = new Educacion
                        {
                            NivelEducativo = "High School",
                            Titulo = "High School Diploma",
                            Institucion = "Marymount High School",
                            CampoEstudio = "General Studies",
                            AnoGraduacion = 1998,
                            Certificaciones = new List<string> { "Beauty Industry Certification", "Business Management" }
                        }
                    }
                },
                new Persona
                {
                    Id = 2,
                    Nombre = "Kourtney",
                    Apellido = "Kardashian",
                    Edad = 44,
                    Email = "kourtney.kardashian@email.com",
                    FechaRegistro = DateTime.Now.AddDays(-5),
                    Activo = true,
                    Telefonos = new List<string> { "555-0003" },
                    Ubicacion = CrearUbicacionCalabasas(),
                    InformacionProfesional = new InformacionProfesional
                    {
                        Cargo = "Founder & Creative Director",
                        Empresa = "Poosh",
                        Industria = "Lifestyle & Wellness",
                        SalarioAnual = 65000000m,
                        AnosExperiencia = 12,
                        Habilidades = new List<string> { "Content Creation", "Wellness Coaching", "Brand Strategy" },
                        FechaInicioTrabajo = DateTime.Now.AddYears(-5),
                        TrabajoRemoto = true,
                        Educacion = new Educacion
                        {
                            NivelEducativo = "Bachelor's Degree",
                            Titulo = "Bachelor of Arts",
                            Institucion = "University of Arizona",
                            CampoEstudio = "Theatre Arts",
                            AnoGraduacion = 2002,
                            Gpa = 3.2
                        }
                    }
                },
                new Persona
                {
                    Id = 3,
                    Nombre = "Khloé",
                    Apellido = "Kardashian",
                    Edad = 39,
                    Email = "khloe.kardashian@email.com",
                    FechaRegistro = DateTime.Now.AddDays(-15),
                    Activo = false,
                    Telefonos = new List<string> { "555-0004", "555-0005", "555-0006" },
                    Ubicacion = CrearUbicacionHiddenHills(),
                    InformacionProfesional = new InformacionProfesional
                    {
                        Cargo = "Co-Founder",
                        Empresa = "Good American",
                        Industria = "Fashion & Retail",
                        SalarioAnual = 40000000m,
                        AnosExperiencia = 10,
                        Habilidades = new List<string> { "Fashion Design", "Body Positivity Advocacy", "TV Production" },
                        FechaInicioTrabajo = DateTime.Now.AddYears(-7),
                        TrabajoRemoto = false,
                        Educacion = new Educacion
                        {
                            NivelEducativo = "High School",
                            Titulo = "High School Diploma",
                            Institucion = "Marymount High School",
                            CampoEstudio = "General Studies",
                            AnoGraduacion = 2001
                        }
                    }
                },
                new Persona
                {
                    Id = 4,
                    Nombre = "Kylie",
                    Apellido = "Jenner",
                    Edad = 26,
                    Email = "kylie.jenner@email.com",
                    FechaRegistro = DateTime.Now.AddDays(-2),
                    Activo = true,
                    Telefonos = new List<string> { "555-0007" },
                    Ubicacion = CrearUbicacionBeverly(),
                    InformacionProfesional = new InformacionProfesional
                    {
                        Cargo = "Founder & CEO",
                        Empresa = "Kylie Cosmetics",
                        Industria = "Beauty & Cosmetics",
                        SalarioAnual = 900000000m,
                        AnosExperiencia = 8,
                        Habilidades = new List<string> { "Product Development", "Social Media Marketing", "Brand Building" },
                        FechaInicioTrabajo = DateTime.Now.AddYears(-9),
                        TrabajoRemoto = false,
                        Educacion = new Educacion
                        {
                            NivelEducativo = "Homeschooled",
                            Titulo = "High School Diploma",
                            Institucion = "Laurel Springs School",
                            CampoEstudio = "General Studies",
                            AnoGraduacion = 2015,
                            EstudioExtranjero = false
                        }
                    }
                },
                new Persona
                {
                    Id = 5,
                    Nombre = "Kendall",
                    Apellido = "Jenner",
                    Edad = 28,
                    Email = "kendall.jenner@email.com",
                    FechaRegistro = DateTime.Now.AddDays(-20),
                    Activo = true,
                    Telefonos = new List<string> { "555-0008", "555-0009" },
                    Ubicacion = CrearUbicacionManhattan(),
                    InformacionProfesional = new InformacionProfesional
                    {
                        Cargo = "Supermodel & Brand Ambassador",
                        Empresa = "IMG Models",
                        Industria = "Fashion & Modeling",
                        SalarioAnual = 22500000m,
                        AnosExperiencia = 12,
                        Habilidades = new List<string> { "High Fashion Modeling", "Runway Walking", "Photography", "Brand Partnerships" },
                        FechaInicioTrabajo = DateTime.Now.AddYears(-12),
                        TrabajoRemoto = false,
                        Educacion = new Educacion
                        {
                            NivelEducativo = "Homeschooled",
                            Titulo = "High School Diploma",
                            Institucion = "Sierra Canyon School",
                            CampoEstudio = "General Studies",
                            AnoGraduacion = 2014,
                            EstudioExtranjero = true,
                            Certificaciones = new List<string> { "Professional Modeling Certificate" }
                        }
                    }
                }
            };
        }

        /// <summary>
        /// Crea una nueva persona con datos aleatorios
        /// </summary>
        /// <param name="id">ID de la persona</param>
        /// <returns>Nueva persona con datos aleatorios</returns>
        public static Persona CrearPersonaAleatoria(int id)
        {
            var nombres = new[] { "Kris", "Rob", "Scott", "Travis", "Pete", "Kanye", "Tristan", "Caitlyn" };
            var apellidos = new[] { "Jenner", "Kardashian", "Disick", "Scott", "Davidson", "West", "Thompson", "Jenner" };
            
            var random = new Random();
            var nombre = nombres[random.Next(nombres.Length)];
            var apellido = apellidos[random.Next(apellidos.Length)];
            
            return new Persona
            {
                Id = id,
                Nombre = nombre,
                Apellido = apellido,
                Edad = random.Next(18, 65),
                Email = $"{nombre.ToLower()}.{apellido.ToLower()}@email.com",
                FechaRegistro = DateTime.Now.AddDays(-random.Next(1, 365)),
                Activo = random.Next(0, 10) < 8, // 80% probabilidad de estar activo
                Telefonos = GenerarTelefonos(random),
                Ubicacion = CrearUbicacionAleatoria(random),
                InformacionProfesional = CrearInformacionProfesionalAleatoria(random)
            };
        }

        // Métodos para crear ubicaciones específicas
        private static Ubicacion CrearUbicacionLosAngeles()
        {
            return new Ubicacion
            {
                Pais = new Pais { Codigo = "US", Nombre = "Estados Unidos", CodigoTelefonico = "+1", Moneda = "USD" },
                Estado = new Estado { Id = 5, Codigo = "CA", Nombre = "California", Capital = "Sacramento", Poblacion = 39538223 },
                Condado = new Condado 
                { 
                    Id = 1, 
                    Nombre = "Los Angeles County", 
                    Sede = "Los Angeles", 
                    Area = 12305.6, 
                    Poblacion = 10014009,
                    CodigoPostal = "90210",
                    InformacionAdicional = new InformacionAdicional
                    {
                        FechaFundacion = new DateTime(1850, 2, 18),
                        AltitudPromedio = 93,
                        ZonaHoraria = "PST",
                        IndustriasPrincipales = new List<string> { "Entertainment", "Technology", "Fashion", "Aerospace" },
                        SitiosTuristicos = new List<string> { "Hollywood", "Beverly Hills", "Santa Monica", "Malibu" },
                        Clima = "Mediterranean"
                    }
                },
                Direccion = "1234 Rodeo Drive",
                CodigoPostal = "90210",
                Coordenadas = new Coordenadas { Latitud = 34.0522, Longitud = -118.2437, Altitud = 93, Precision = 10 }
            };
        }

        private static Ubicacion CrearUbicacionCalabasas()
        {
            return new Ubicacion
            {
                Pais = new Pais { Codigo = "US", Nombre = "Estados Unidos", CodigoTelefonico = "+1", Moneda = "USD" },
                Estado = new Estado { Id = 5, Codigo = "CA", Nombre = "California", Capital = "Sacramento", Poblacion = 39538223 },
                Condado = new Condado 
                { 
                    Id = 2, 
                    Nombre = "Ventura County", 
                    Sede = "Ventura", 
                    Area = 4845.9, 
                    Poblacion = 843843,
                    CodigoPostal = "91302",
                    InformacionAdicional = new InformacionAdicional
                    {
                        ZonaHoraria = "PST",
                        Clima = "Mediterranean",
                        IndustriasPrincipales = new List<string> { "Agriculture", "Technology", "Tourism" }
                    }
                },
                Direccion = "5678 Hidden Valley Road",
                CodigoPostal = "91302",
                Coordenadas = new Coordenadas { Latitud = 34.1686, Longitud = -118.6648 }
            };
        }

        private static Ubicacion CrearUbicacionHiddenHills()
        {
            return new Ubicacion
            {
                Pais = new Pais { Codigo = "US", Nombre = "Estados Unidos", CodigoTelefonico = "+1", Moneda = "USD" },
                Estado = new Estado { Id = 5, Codigo = "CA", Nombre = "California", Capital = "Sacramento", Poblacion = 39538223 },
                Condado = new Condado 
                { 
                    Id = 1, 
                    Nombre = "Los Angeles County", 
                    Sede = "Los Angeles", 
                    Area = 12305.6, 
                    Poblacion = 10014009,
                    CodigoPostal = "91344"
                },
                Direccion = "9012 Mountain View Lane",
                CodigoPostal = "91344",
                Coordenadas = new Coordenadas { Latitud = 34.1661, Longitud = -118.6431 }
            };
        }

        private static Ubicacion CrearUbicacionBeverly()
        {
            return new Ubicacion
            {
                Pais = new Pais { Codigo = "US", Nombre = "Estados Unidos", CodigoTelefonico = "+1", Moneda = "USD" },
                Estado = new Estado { Id = 5, Codigo = "CA", Nombre = "California", Capital = "Sacramento", Poblacion = 39538223 },
                Condado = new Condado 
                { 
                    Id = 1, 
                    Nombre = "Los Angeles County", 
                    Sede = "Los Angeles", 
                    Area = 12305.6, 
                    Poblacion = 10014009,
                    CodigoPostal = "90212"
                },
                Direccion = "3456 Beverly Hills Drive",
                CodigoPostal = "90212",
                Coordenadas = new Coordenadas { Latitud = 34.0736, Longitud = -118.4004 }
            };
        }

        private static Ubicacion CrearUbicacionManhattan()
        {
            return new Ubicacion
            {
                Pais = new Pais { Codigo = "US", Nombre = "Estados Unidos", CodigoTelefonico = "+1", Moneda = "USD" },
                Estado = new Estado { Id = 33, Codigo = "NY", Nombre = "New York", Capital = "Albany", Poblacion = 19453561 },
                Condado = new Condado 
                { 
                    Id = 10, 
                    Nombre = "New York County", 
                    Sede = "Manhattan", 
                    Area = 87.5, 
                    Poblacion = 1585873,
                    CodigoPostal = "10001",
                    InformacionAdicional = new InformacionAdicional
                    {
                        ZonaHoraria = "EST",
                        Clima = "Humid continental",
                        IndustriasPrincipales = new List<string> { "Finance", "Media", "Technology", "Fashion" },
                        SitiosTuristicos = new List<string> { "Times Square", "Central Park", "Empire State Building" }
                    }
                },
                Direccion = "7890 Fifth Avenue",
                CodigoPostal = "10001",
                Coordenadas = new Coordenadas { Latitud = 40.7589, Longitud = -73.9851 }
            };
        }

        private static Ubicacion CrearUbicacionAleatoria(Random random)
        {
            var ubicaciones = new[]
            {
                CrearUbicacionLosAngeles(),
                CrearUbicacionCalabasas(),
                CrearUbicacionHiddenHills(),
                CrearUbicacionBeverly(),
                CrearUbicacionManhattan()
            };
            
            return ubicaciones[random.Next(ubicaciones.Length)];
        }

        private static InformacionProfesional CrearInformacionProfesionalAleatoria(Random random)
        {
            var cargos = new[] { "Manager", "Director", "Consultant", "Producer", "Entrepreneur" };
            var empresas = new[] { "Media Corp", "Fashion House", "Tech Startup", "Entertainment Group" };
            var industrias = new[] { "Entertainment", "Fashion", "Technology", "Media" };
            
            return new InformacionProfesional
            {
                Cargo = cargos[random.Next(cargos.Length)],
                Empresa = empresas[random.Next(empresas.Length)],
                Industria = industrias[random.Next(industrias.Length)],
                SalarioAnual = random.Next(50000, 500000),
                AnosExperiencia = random.Next(1, 20),
                Habilidades = new List<string> { "Management", "Communication", "Leadership" },
                TrabajoRemoto = random.Next(0, 2) == 1,
                Educacion = new Educacion
                {
                    NivelEducativo = "Bachelor's Degree",
                    Titulo = "Bachelor of Arts",
                    Institucion = "University of California",
                    AnoGraduacion = random.Next(1995, 2020)
                }
            };
        }

        /// <summary>
        /// Genera una lista aleatoria de teléfonos
        /// </summary>
        /// <param name="random">Generador de números aleatorios</param>
        /// <returns>Lista de teléfonos generados</returns>
        private static List<string> GenerarTelefonos(Random random)
        {
            var cantidadTelefonos = random.Next(1, 4); // 1 a 3 teléfonos
            var telefonos = new List<string>();

            for (int i = 0; i < cantidadTelefonos; i++)
            {
                var numero = $"555-{random.Next(1000, 9999):D4}";
                telefonos.Add(numero);
            }

            return telefonos;
        }
    }
}

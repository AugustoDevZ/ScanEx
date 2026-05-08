using System;
using System.Collections.Generic;
using System.Drawing;

namespace PedidoUpdate.Propiedades
{
    public class PaisesImage
    {
        
        public static List<string> paisesActivos = new List<string> ();

        public static Dictionary<string, short> coordenadasPaises = new Dictionary<string, short>()
        {

            
            { ".pe", 1 }, // Perú
            { ".ar", 1}, //argentina
            { ".bo", 1 }, // bolivia
            { ".br", 1 }, // brasil
            { ".uy", 1 }, // uruguay
            { ".py", 1 }, // paraguay
            { ".gf", 1 }, // Guayana Francesa
            { ".sr", 1 }, // surinam
            { ".gy", 1 }, // Guyana 
            { ".ve", 1 }, //Venezuela
            { ".co", 1 }, //Colombia
            { ".ec", 1 }, //Ecuador
            
            { ".pa", 2 }, //Panamà
            { ".cr", 2 }, //Costa rica
            { ".ni", 2}, //Nicaragua
            { ".sv", 2 }, //El salvador
            { ".hn", 2 }, //Honduras
            { ".gt", 2 }, //Guatemala
            { ".bz", 2 }, //Belice
            { ".mx", 2 }, //mexico

            { ".bs",2 }, //Bahamas
            { ".cu", 2 }, //Cuba
            { ".jm", 2 }, //Jamaica
            { ".ht", 2}, //Haitiaica
            { ".do",2}, //republica dominicana
            { ".pr",2 }, //puertorico

            { ".us", 4 }, //EEUU
            { ".ca", 4 }, //canadà

            { ".gl", 3 }, //Groenlandia
            { ".za",3 }, //sudáfrica
            { ".ls", 3 }, //Lesoto
            { ".sz",3 }, //Esuatini

            { ".na", 3 }, //Namibia
            { ".bw",3 }, //Botsuana
            { ".zw", 3 }, //Zimbabue
            { ".mz",3 }, //Mozambique
            { ".mw", 3 }, //Malavi
            { ".zm", 3 }, //Zambia
            { ".ao", 3 }, //Angola
            { ".tz", 3 }, //Tanzania
            { ".cd",3 }, //República democrática del congo
            { ".bi", 3 }, //Burudi
            { ".rw", 3 }, //Ruanda
            { ".cg", 3 }, //Congo
            { ".ga",3 }, //Gabán

            { ".ug", 3 }, //Uganda
            { ".ke", 3 }, //Kenia
            { ".so", 3 }, //Samalia
            { ".et", 3 }, //Etiopía
            { ".ss", 3 }, //Sudán del sur

            { ".cf",3 }, //republica centroafricana
            { ".cm",3 }, //camerún
            { ".ng",3 }, //Nigera
            { ".td",3}, //Chad
            { ".sd", 3 }, //Sudán
            { ".eg", 3 }, //Egipto
            { ".ly", 3}, //Libia
            { ".dz", 3 }, //Argelia
            { ".ml", 3}, //Malí
            { ".ne",3 }, //Niger
            { ".bf",3 }, //BurkinaFaso
            { ".gh", 3 }, //Ghana
            { ".tg", 3 }, //Togo
            { ".bj", 3 }, //Bening
            { ".ci", 3}, //Costa de marfil

            { ".lr", 3 }, //Liberia
            { ".sl",3}, //Sierra Leona
            { ".gn", 3}, //Guinea
            { ".gw", 3 }, //Guinea Bisau

            { ".sn",3}, //Senegal
            { ".gm", 3}, //Gambia
            { ".mr", 3 }, //mauritania
            { ".eh", 3 }, //Sahara Occidental
            { ".ma", 3 }, //Marruecos

            { ".es", 6 }, //España
            { ".pt", 6 },//FromArgb(100, 100, 96) }, //Portugal
            { ".ic", 6 },//FromArgb(100, 100, 97) }, //Canarias

            { ".ye", 6 },//FromArgb(100, 100, 300) }, //Yemen
            { ".om", 6 },//FromArgb(100, 100, 301) }, //Omán
            { ".sa", 6 },//FromArgb(100, 100, 302) }, //Arabia saudita
            { ".iq", 6 },//FromArgb(100, 100, 303) }, //Irak
            { ".ae", 6 },//FromArgb(100, 100, 304) }, //EAU
            { ".jo", 6 },//FromArgb(100, 100, 305) }, //Jordania
            { ".sy", 6 },//FromArgb(100, 100, 306) }, //Siria
            { ".il", 6 },//FromArgb(100, 100, 307) }, //Israel
            { ".tr", 6 },//FromArgb(100, 100, 308) }, //Turquia
            { ".ir", 6 },//FromArgb(100, 100, 309) }, //Irán
            { ".kw", 6 },//FromArgb(100, 100, 310) }, //Kuewait
            { ".cy", 6 },//FromArgb(100, 100, 311) }, //Chipré
            { ".lb", 6 },//FromArgb(100, 100, 312) }, //Libano

            { ".af", 6 },//FromArgb(100, 100, 313) }, //Afganistan
            { ".pk", 6 },//FromArgb(100, 100, 314) }, //Pakistan
            { ".in", 6 },//FromArgb(100, 100, 315) }, //India
            { ".cn", 6 },//FromArgb(100, 100, 316) }, //China
            { ".np", 6 },//FromArgb(100, 100, 317) }, //Nepal
            { ".bt", 6 },//FromArgb(100, 100, 318) }, //Bután
            { ".bd", 6 },//FromArgb(100, 100, 319) }, //Banglades
            { ".mm", 6 },//FromArgb(100, 100, 320) }, //myanmar
            { ".th", 6 },//FromArgb(100, 100, 321) }, //Tailandia
            { ".la", 6 },//FromArgb(100, 100, 322) }, //Laos
            { ".kh", 6 },//FromArgb(100, 100, 323) }, //Camboya
            { ".vn", 6 },//FromArgb(100, 100, 324) }, //Vietnan
            { ".lk", 7 },//FromArgb(100, 100, 325) }, //Sri Lanka
            { ".my", 7 },//FromArgb(100, 100, 326) }, //Malasia
            { ".id", 7 },//FromArgb(100, 100, 327) }, //Indonesia
            { ".au", 7 },//FromArgb(100, 100, 328) }, //Australia
            { ".ph", 7 },//FromArgb(100, 100, 329) }, //Filipinas
            { ".nz", 8 },//FromArgb(100, 100, 330) }, //Nueva zelanda
            { ".pg", 7 },//FromArgb(100, 100, 331) }, //Papúa Nueva Guinea

            { ".ru", 8 },//FromArgb(100, 100, 332) }, //Rusia
            { ".kz", 8 },//FromArgb(100, 100, 333) }, //Kazajistan
            { ".tm", 8 },//FromArgb(100, 100, 334) }, //Turkmeistan
            { ".kg", 8 },//FromArgb(100, 100, 335) }, //Kirguistán
            { ".tj", 8 },//FromArgb(100, 100, 336) }, //Taykistan
            { ".uz", 8 },//FromArgb(100, 100, 337) }, //Uzbekistan
            { ".mn", 8 },//FromArgb(100, 100, 338) }, //Mongolia

            { ".otros", 6 },//FromArgb(100, 100, 339) }, //Otros países
        };
    }
}

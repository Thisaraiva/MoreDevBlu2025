using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Espeiceneitor.Entidades
{
    public class Astronauta
    {
        private static int _Index = 1;
        public static List<Astronauta> _Astronautas = new List<Astronauta>()
        {
        // 50 objetos para a sua lista inicial
        new Astronauta("Neil Armstrong", DateTime.MinValue, "EUA"),
        new Astronauta("Yuri Gagarin", DateTime.MinValue, "Rússia"),
        new Astronauta("Valentina Tereshkova", DateTime.MinValue, "Rússia"),
        new Astronauta("Buzz Aldrin", DateTime.MinValue, "EUA"),
        new Astronauta("John Glenn", DateTime.MinValue, "EUA"),
        new Astronauta("Alan Shepard", DateTime.MinValue, "EUA"),
        new Astronauta("Sally Ride", DateTime.MinValue, "EUA"),
        new Astronauta("Alexei Leonov", DateTime.MinValue, "Rússia"),
        new Astronauta("Guion Bluford", DateTime.MinValue, "EUA"),
        new Astronauta("Mae Jemison", DateTime.MinValue, "EUA"),
        new Astronauta("Chris Hadfield", DateTime.MinValue, "Canadá"),
        new Astronauta("Wang Yaping", DateTime.MinValue, "China"),
        new Astronauta("Tim Peake", DateTime.MinValue, "Reino Unido"),
        new Astronauta("Samantha Cristoforetti", DateTime.MinValue, "Itália"),
        new Astronauta("Marcos Pontes", DateTime.MinValue, "Brasil"),
        new Astronauta("Pedro Duque", DateTime.MinValue, "Espanha"),
        new Astronauta("Claudie Haigneré", DateTime.MinValue, "França"),
        new Astronauta("Helen Sharman", DateTime.MinValue, "Reino Unido"),
        new Astronauta("Gherman Titov", DateTime.MinValue, "Rússia"),
        new Astronauta("John Young", DateTime.MinValue, "EUA"),
        new Astronauta("Scott Kelly", DateTime.MinValue, "EUA"),
        new Astronauta("Mikhail Kornienko", DateTime.MinValue, "Rússia"),
        new Astronauta("Sergei Krikalev", DateTime.MinValue, "Rússia"),
        new Astronauta("Peggy Whitson", DateTime.MinValue, "EUA"),
        new Astronauta("Sunita Williams", DateTime.MinValue, "EUA"),
        new Astronauta("Andreas Mogensen", DateTime.MinValue, "Dinamarca"),
        new Astronauta("Thomas Pesquet", DateTime.MinValue, "França"),
        new Astronauta("Akihiko Hoshide", DateTime.MinValue, "Japão"),
        new Astronauta("Karen Nyberg", DateTime.MinValue, "EUA"),
        new Astronauta("Doug Hurley", DateTime.MinValue, "EUA"),
        new Astronauta("Bob Behnken", DateTime.MinValue, "EUA"),
        new Astronauta("Shannon Walker", DateTime.MinValue, "EUA"),
        new Astronauta("Joseph Acaba", DateTime.MinValue, "EUA"),
        new Astronauta("Jean-Jacques Favier", DateTime.MinValue, "França"),
        new Astronauta("Dirk Frimout", DateTime.MinValue, "Bélgica"),
        new Astronauta("Ulf Merbold", DateTime.MinValue, "Alemanha"),
        new Astronauta("Patrick Baudry", DateTime.MinValue, "França"),
        new Astronauta("Rodolfo Neri Vela", DateTime.MinValue, "México"),
        new Astronauta("Ilan Ramon", DateTime.MinValue, "Israel"),
        new Astronauta("Arnaldo Tamayo Méndez", DateTime.MinValue, "Cuba"),
        new Astronauta("Jügderdemidiin Gürragchaa", DateTime.MinValue, "Mongólia"),
        new Astronauta("Dumitru Prunariu", DateTime.MinValue, "Romênia"),
        new Astronauta("Bertalan Farkas", DateTime.MinValue, "Hungria"),
        new Astronauta("Nguyễn Tuân", DateTime.MinValue, "Vietnã"),
        new Astronauta("Linh Hào", DateTime.MinValue, "Vietnã"),
        new Astronauta("Georgi Ivanov", DateTime.MinValue, "Bulgária"),
        new Astronauta("Aleksandr Viktorenko", DateTime.MinValue, "Rússia"),
        new Astronauta("Anousheh Ansari", DateTime.MinValue, "Irã"),
        new Astronauta("Mark Shuttleworth", DateTime.MinValue, "África do Sul"),
        new Astronauta("Dennis Tito", DateTime.MinValue, "EUA")
    };

        public static List<Astronauta> Astronautas
        {
            get
            {
                var retorno = new List<Astronauta>();
                retorno.AddRange(_Astronautas);

                return retorno;
            }
        }

        public int Id { get; private set; }
        public string Nome { get; set; }
        public DateTime DataNascimento { get; set; }
        public string Origem { get; set; }

        public Astronauta(string nome, DateTime dataNascimento, string origem)
        {
            Id = _Index;
            Nome = nome;
            DataNascimento = dataNascimento;
            Origem = origem;

            _Index++;
        }

        public void Create()
        {
            if (string.IsNullOrWhiteSpace(Nome))
            {
                throw new Exception("É impossível salvar um astronauta sem nome!");
            }

            _Astronautas.Add(this); // Adiciona na lista o proprio objeto
        }
    }
}
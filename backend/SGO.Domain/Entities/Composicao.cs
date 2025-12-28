using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SGO.Domain.Entities;

    public class Composicao
    {
        public Guid Id{ get; private set; }
        public string Descricao { get; set;}
        //lista para guardar os insumos que compõem esse serviço
        public List<Insumo>Insumos { get;private set;} = new();
        public decimal CustoTotal{ get; private set;}

        public Composicao(string descricao)
        {
            Id = Guid.NewGuid();
            Descricao = descricao;
        }

    }

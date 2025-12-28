using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SGO.Domain.Entities;

    public class Insumo
    {
        public Guid Id { get; private set; }
        public string Descricao { get; private set;}
        public string Unidade{ get; private set;}
        public decimal PrecoUnitario{ get; private set;}

        public Insumo(string descricao, string unidade, decimal precoUnitario)
        {
            Id = Guid.NewGuid();
            Descricao = descricao;
            Unidade = unidade;
            PrecoUnitario = precoUnitario;
        }
    }

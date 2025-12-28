using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SGO.Domain.Entities;

    public class LancamentoFinanceiro
    {
        public Guid id { get; private set; }
        public Guid ObraId { get; private set; }
        public string Tipo { get; private set; } //receita ou despesa 
        public decimal Valor { get; private set; }
        public DateTime Data { get; private set; }
        public string NumeroNotaFiscal { get; private set;}

        public LancamentoFinanceiro(Guid obraId, string tipo, decimal valor, string nf)
        {
            id = Guid.NewGuid();
            ObraId = obraId;
            Tipo = tipo;
            Valor = valor;
            Data = DateTime.Now;
            NumeroNotaFiscal = nf;
        }
    }

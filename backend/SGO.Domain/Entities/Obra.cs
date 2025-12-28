using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SGO.Domain.Entities
{
    public class Obra
    {
        //identificadores
        //private set -> o valor so pode ser alterado por dentro da classe
        public Guid Id { get; private set; } // utilização do guid (global unique identifer) para segurança e sincronização off
        public string Nome { get; private set; }
        public string Endereco { get; private set; }
        public string Cliente { get; private set; }
        

        //Datas de cronograma
        public DateTime DataInicio { get; private set;}
        public DateTime? DataFimPrevista { get; private set;}
        public DateTime? DataFimReal { get; private set;}

        //financeiro e status 
        public decimal ValorTotalOrcado { get; private set; }
        public decimal BdiAplicado { get; private set; }
        public ObraStatus Status { get; private set; }

        public Obra(string nome, string cliente, string endereco, decimal bdi)
        {
            if(string.IsNullOrEmpty(nome)) throw new ArgumentNullException("Nome é obrigatorio");
            if(bdi < 0)throw new ArgumentException("BDI não pode ser negativo");

            Id = Guid.NewGuid();
            Nome = nome;
            Cliente = cliente;
            Endereco = endereco;
            BdiAplicado = bdi;
            DataInicio = DateTime.Now;
            Status = ObraStatus.Planejamento; //começa sempre no status inicial
        }

        public void AlterarStatus(ObraStatus novoStatus)
        {
            //colocar mais regras
            Status = novoStatus;
        }

        public enum ObraStatus
        {
            Planejamento = 0,
            EmExecucao= 1,
            Finalizada= 2,
            Pausada = 3
        }
    }
}
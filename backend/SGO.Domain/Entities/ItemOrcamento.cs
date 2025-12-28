using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;

namespace SGO.Domain.Entities;

    public class ItemOrcamento
    {
        public Guid Id { get; private set; }
         public Guid ObraId { get; private set; }
         public Guid ComposicaoId {  get; private set;}
         public decimal Quantidade { get; private set; }
        public decimal PrecoUnitario {get; private set; }

        public ItemOrcamento (Guid obraId, Guid composicaoId, decimal quantidade, decimal precoVenda)
        {
            Id = Guid.NewGuid();
            ObraId = obraId;
            ComposicaoId = composicaoId;
            Quantidade = quantidade;
            PrecoUnitario = precoVenda;
        }

         //propriedade que calcula quantidade x preço 
        public decimal Subtotal => Quantidade * PrecoUnitario;

    }

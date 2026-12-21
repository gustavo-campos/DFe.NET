/********************************************************************************/
/* Projeto: Biblioteca ZeusNFe                                                  */
/* Biblioteca C# para emissão de Nota Fiscal Eletrônica - NFe e Nota Fiscal de  */
/* Consumidor Eletrônica - NFC-e (http://www.nfe.fazenda.gov.br)                */
/*                                                                              */
/* Direitos Autorais Reservados (c) 2014 Adenilton Batista da Silva             */
/*                                       Zeusdev Tecnologia LTDA ME             */
/*                                                                              */
/*  Você pode obter a última versão desse arquivo no GitHub                     */
/* localizado em https://github.com/adeniltonbs/Zeus.Net.NFe.NFCe               */
/*                                                                              */
/*                                                                              */
/*  Esta biblioteca é software livre; você pode redistribuí-la e/ou modificá-la */
/* sob os termos da Licença Pública Geral Menor do GNU conforme publicada pela  */
/* Free Software Foundation; tanto a versão 2.1 da Licença, ou (a seu critério) */
/* qualquer versão posterior.                                                   */
/*                                                                              */
/*  Esta biblioteca é distribuída na expectativa de que seja útil, porém, SEM   */
/* NENHUMA GARANTIA; nem mesmo a garantia implícita de COMERCIABILIDADE OU      */
/* ADEQUAÇÃO A UMA FINALIDADE ESPECÍFICA. Consulte a Licença Pública Geral Menor*/
/* do GNU para mais detalhes. (Arquivo LICENÇA.TXT ou LICENSE.TXT)              */
/*                                                                              */
/*  Você deve ter recebido uma cópia da Licença Pública Geral Menor do GNU junto*/
/* com esta biblioteca; se não, escreva para a Free Software Foundation, Inc.,  */
/* no endereço 59 Temple Street, Suite 330, Boston, MA 02111-1307 USA.          */
/* Você também pode obter uma copia da licença em:                              */
/* http://www.opensource.org/licenses/lgpl-license.php                          */
/*                                                                              */
/* Zeusdev Tecnologia LTDA ME - adenilton@zeusautomacao.com.br                  */
/* http://www.zeusautomacao.com.br/                                             */
/* Rua Comendador Francisco josé da Cunha, 111 - Itabaiana - SE - 49500-000     */
/********************************************************************************/
using System;
using System.Xml.Serialization;

namespace NFAg.Classes.Informacoes
{
    /// <summary>dest - Identificação do destinatário da NFAg (MOC Anexo I 1.00l, §3).</summary>
    [Serializable]
    public class DestNFAg
    {
        /// <summary>xNome - Razão social ou nome do destinatário (2-60)</summary>
        [XmlElement("xNome")]
        public string xNome { get; set; }

        /// <summary>#44 - CNPJ - Número do CNPJ (TCnpjOpc; choice CNPJ | CPF | idOutros)</summary>
        [XmlElement("CNPJ")]
        public string CNPJ { get; set; }

        /// <summary>#45 - CPF - Número do CPF (choice CNPJ | CPF | idOutros)</summary>
        [XmlElement("CPF")]
        public string CPF { get; set; }

        /// <summary>idOutros - Identificação do destinatário outros: estrangeiro, indígena (código do RANI), quilombola etc. (2-20; choice CNPJ | CPF | idOutros)</summary>
        [XmlElement("idOutros")]
        public string idOutros { get; set; }

        /// <summary>#47 - IE - Inscrição Estadual do destinatário (TIeDest: até 14 dígitos ou ISENTO; opcional)</summary>
        [XmlElement("IE")]
        public string IE { get; set; }

        /// <summary>#48 - IM - Inscrição Municipal (1-15; opcional)</summary>
        [XmlElement("IM")]
        public string IM { get; set; }

        /// <summary>cNIS - Número da Identificação Social - NIS (15 dígitos; choice opcional cNIS | NB)</summary>
        [XmlElement("cNIS")]
        public string cNIS { get; set; }

        /// <summary>NB - Número do Benefício (10 dígitos; choice opcional cNIS | NB)</summary>
        [XmlElement("NB")]
        public string NB { get; set; }

        /// <summary>#51 - xNomeAdicional - Nome de destinatário adicional, ex.: cônjuge (2-60; opcional)</summary>
        [XmlElement("xNomeAdicional")]
        public string xNomeAdicional { get; set; }

        /// <summary>#52 - enderDest - Endereço do destinatário (TEndeEmi) (ver <see cref="EnderecoNFAg"/>)</summary>
        [XmlElement("enderDest")]
        public EnderecoNFAg enderDest { get; set; }
    }
}

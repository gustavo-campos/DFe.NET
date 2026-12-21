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
using NF3e.Classes.Flags;

namespace NF3e.Classes.Informacoes
{
    /// <summary>#35 - dest - Identificação do destinatário / acessante.</summary>
    [Serializable]
    public class DestNF3e
    {
        /// <summary>#36 - xNome - Razão social ou Nome do destinatário (2-60)</summary>
        [XmlElement("xNome")]
        public string xNome { get; set; }

        /// <summary>#37 - CNPJ - Número do CNPJ (choice CNPJ | CPF | idOutros)</summary>
        [XmlElement("CNPJ")]
        public string CNPJ { get; set; }

        /// <summary>#38 - CPF - Número do CPF (choice CNPJ | CPF | idOutros)</summary>
        [XmlElement("CPF")]
        public string CPF { get; set; }

        /// <summary>#39 - idOutros - Identificação do destinatário outros (choice CNPJ | CPF | idOutros)</summary>
        [XmlElement("idOutros")]
        public string idOutros { get; set; }

        /// <summary>#40 - indIEDest - Indicador da IE do Destinatário/Acessante: 1 - Contribuinte ICMS; 2 - Contribuinte isento; 9 - Não Contribuinte</summary>
        [XmlElement("indIEDest")]
        public IndicadorIEDestinatarioNF3e indIEDest { get; set; }

        /// <summary>#41 - IE - Inscrição Estadual do destinatário (opcional)</summary>
        [XmlElement("IE")]
        public string IE { get; set; }

        /// <summary>#42 - IM - Inscrição Municipal (opcional)</summary>
        [XmlElement("IM")]
        public string IM { get; set; }

        /// <summary>#43 - cNIS - Número da Identificação Social - NIS (15 dígitos; choice opcional cNIS | NB)</summary>
        [XmlElement("cNIS")]
        public string cNIS { get; set; }

        /// <summary>NB - Número do Benefício (10 dígitos; choice opcional cNIS | NB)</summary>
        [XmlElement("NB")]
        public string NB { get; set; }

        /// <summary>#44 - xNomeAdicional - Nome de destinatário adicional (opcional)</summary>
        [XmlElement("xNomeAdicional")]
        public string xNomeAdicional { get; set; }

        /// <summary>#45 - enderDest - Endereço do destinatário / acessante (TEndeEmi) (ver <see cref="EnderecoNF3e"/>)</summary>
        [XmlElement("enderDest")]
        public EnderecoNF3e enderDest { get; set; }
    }
}

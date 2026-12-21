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

namespace NF3e.Classes.Informacoes
{
    /// <summary>#71 - gNF - Informação da NF modelo 06 referenciada.</summary>
    [Serializable]
    public class GNFNF3e
    {
        /// <summary>#72 - CNPJ - CNPJ do emitente da NF modelo 06</summary>
        [XmlElement("CNPJ")]
        public string CNPJ { get; set; }

        /// <summary>#73 - serie - Série da NF modelo 06 (1-3)</summary>
        [XmlElement("serie")]
        public string serie { get; set; }

        /// <summary>#74 - nNF - Número da NF modelo 06</summary>
        [XmlElement("nNF")]
        public string nNF { get; set; }

        /// <summary>#75 - CompetEmis - Ano e mês da emissão da NF (AAAAMM)</summary>
        [XmlElement("CompetEmis")]
        public string CompetEmis { get; set; }

        /// <summary>#76 - CompetApur - Ano e mês de apuração da NF (AAAAMM)</summary>
        [XmlElement("CompetApur")]
        public string CompetApur { get; set; }

        /// <summary>#77 - hash115 - Hash do registro no arquivo do convênio 115 (base64, opcional)</summary>
        [XmlElement("hash115")]
        public string hash115 { get; set; }
    }
}

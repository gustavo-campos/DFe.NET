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
using NFCom.Classes.Flags;

namespace NFCom.Classes.Informacoes
{
    /// <summary>gNF - Informação da NF modelo 21/22 (papel) referenciada: grupo #77 de gSub e grupo gNF de gCofat (este incluído pela NT 2024.002 v1.00, sem nº no MOC).</summary>
    [Serializable]
    public class GNFReferenciada
    {
        /// <summary>#78 - CNPJ - CNPJ do Emitente do Documento Fiscal</summary>
        [XmlElement("CNPJ")]
        public string CNPJ { get; set; }

        /// <summary>#79 - mod - Modelo do documento (21 ou 22)</summary>
        [XmlElement("mod")]
        public ModeloNotaFiscalPapelNFCom mod { get; set; }

        /// <summary>#80 - serie - Série do documento fiscal (3 posições)</summary>
        [XmlElement("serie")]
        public string serie { get; set; }

        /// <summary>#81 - nNF - Número do documento fiscal</summary>
        [XmlElement("nNF")]
        public int nNF { get; set; }

        /// <summary>#82 - CompetEmis - Ano e mês da emissão da NF (AAAAMM)</summary>
        [XmlElement("CompetEmis")]
        public string CompetEmis { get; set; }

        /// <summary>#83 - hash115 - Hash do registro no arquivo do convênio 115 (base64Binary; opcional, exigido a critério da UF - campo 36 do arquivo MESTRE DE DOCUMENTO FISCAL)</summary>
        [XmlElement("hash115")]
        public string hash115 { get; set; }
    }
}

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
using System.Globalization;
using System.Xml.Serialization;
using DFe.Classes.Flags;

namespace NFCom.Classes.Protocolo
{
    /// <summary>PR03 - infProt - Dados do protocolo de status (informações do protocolo de resposta) de <see cref="ProtNFCom"/>.</summary>
    [Serializable]
    public class InfProtNFCom
    {
        /// <summary>PR04 - Id - Identificador da TAG a ser assinada; somente informado se a UF assinar a resposta ("ID" + nProt). Opcional.</summary>
        [XmlAttribute("Id")]
        public string Id { get; set; }

        /// <summary>PR05 - tpAmb - Identificação do Ambiente: 1 - Produção / 2 - Homologação.</summary>
        [XmlElement("tpAmb")]
        public TipoAmbiente tpAmb { get; set; }

        /// <summary>PR06 - verAplic - Versão do Aplicativo que processou a NFCom (TVerAplic, 1-20).</summary>
        [XmlElement("verAplic")]
        public string verAplic { get; set; }

        /// <summary>PR07 - chNFCom - Chave de acesso da NFCom (TChDFe, 44).</summary>
        [XmlElement("chNFCom")]
        public string chNFCom { get; set; }

        /// <summary>PR08 - dhRecbto - Data e hora de processamento (TDateTimeUTC, AAAA-MM-DDTHH:MM:SS TZD).</summary>
        [XmlIgnore]
        public DateTimeOffset dhRecbto { get; set; }

        /// <summary>Proxy de serialização de <see cref="dhRecbto"/>.</summary>
        [XmlElement("dhRecbto")]
        public string ProxydhRecbto
        {
            get { return dhRecbto.ToString("yyyy-MM-ddTHH:mm:sszzz", CultureInfo.InvariantCulture); }
            set { dhRecbto = DateTimeOffset.Parse(value, CultureInfo.InvariantCulture); }
        }

        /// <summary>PR09 - nProt - Número do Protocolo de Status da NFCom (TProt, 16 dígitos). Opcional.</summary>
        [XmlElement("nProt")]
        public string nProt { get; set; }

        /// <summary>PR10 - digVal - Digest Value da NFCom processada (ds:DigestValueType, base64). Opcional.</summary>
        [XmlElement("digVal")]
        public string digVal { get; set; }

        /// <summary>PR11 - cStat - Código do status da resposta para a NFCom (TStat).</summary>
        [XmlElement("cStat")]
        public int cStat { get; set; }

        /// <summary>PR12 - xMotivo - Descrição literal do status da resposta para a NFCom (TMotivo, 1-255).</summary>
        [XmlElement("xMotivo")]
        public string xMotivo { get; set; }
    }
}

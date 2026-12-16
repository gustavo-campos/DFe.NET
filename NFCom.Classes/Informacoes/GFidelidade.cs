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

namespace NFCom.Classes.Informacoes
{
    /// <summary>#220 - gFidelidade - Grupo de informações do programa de fidelidade do assinante.</summary>
    [Serializable]
    public class GFidelidade
    {
        /// <summary>#221 - qtdSaldoPts - Saldo de pontos do cliente na data de referência (1-20 dígitos)</summary>
        [XmlElement("qtdSaldoPts")]
        public string qtdSaldoPts { get; set; }

        /// <summary>#222 - dRefSaldoPts - Data de aferição do saldo de pontos (AAAA-MM-DD)</summary>
        [XmlIgnore]
        public DateTime dRefSaldoPts { get; set; }

        /// <summary>Proxy de serialização de <see cref="dRefSaldoPts"/>.</summary>
        [XmlElement("dRefSaldoPts")]
        public string ProxydRefSaldoPts
        {
            get { return dRefSaldoPts.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture); }
            set { dRefSaldoPts = DateTime.ParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture); }
        }

        /// <summary>#223 - qtdPtsResg - Quantidade de pontos resgatados na data de referência (1-20 dígitos)</summary>
        [XmlElement("qtdPtsResg")]
        public string qtdPtsResg { get; set; }

        /// <summary>#224 - dRefResgPts - Data de resgate dos pontos (AAAA-MM-DD)</summary>
        [XmlIgnore]
        public DateTime dRefResgPts { get; set; }

        /// <summary>Proxy de serialização de <see cref="dRefResgPts"/>.</summary>
        [XmlElement("dRefResgPts")]
        public string ProxydRefResgPts
        {
            get { return dRefResgPts.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture); }
            set { dRefResgPts = DateTime.ParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture); }
        }
    }
}

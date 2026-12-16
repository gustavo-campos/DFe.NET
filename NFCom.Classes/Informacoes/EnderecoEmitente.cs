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
using DFe.Classes.Entidades;
using DFe.Classes.Extensoes;

namespace NFCom.Classes.Informacoes
{
    /// <summary>Tipo Dados do Endereço do emitente (TEndeEmi): usado em emit/enderEmit (#31) e em gFat/enderCorresp (#235).</summary>
    [Serializable]
    public class EnderecoEmitente
    {
        /// <summary>#32/#236 - xLgr - Logradouro</summary>
        [XmlElement("xLgr")]
        public string xLgr { get; set; }

        /// <summary>#33/#237 - nro - Número</summary>
        [XmlElement("nro")]
        public string nro { get; set; }

        /// <summary>#34/#238 - xCpl - Complemento (opcional)</summary>
        [XmlElement("xCpl")]
        public string xCpl { get; set; }

        /// <summary>#35/#239 - xBairro - Bairro</summary>
        [XmlElement("xBairro")]
        public string xBairro { get; set; }

        /// <summary>#36/#240 - cMun - Código do município (tabela do IBGE)</summary>
        [XmlElement("cMun")]
        public string cMun { get; set; }

        /// <summary>#37/#241 - xMun - Nome do município</summary>
        [XmlElement("xMun")]
        public string xMun { get; set; }

        /// <summary>#38/#242 - CEP - CEP (informar zeros não significativos)</summary>
        [XmlElement("CEP")]
        public string CEP { get; set; }

        /// <summary>#39/#243 - UF - Sigla da UF</summary>
        [XmlIgnore]
        public Estado UF { get; set; }

        /// <summary>Proxy de serialização de <see cref="UF"/> (sigla da UF, tipo TUf).</summary>
        [XmlElement("UF")]
        public string ProxyUF
        {
            get { return UF.GetSiglaUfString(); }
            set { UF = UF.SiglaParaEstado(value); }
        }

        /// <summary>#40/#244 - fone - Telefone (7-12 dígitos; opcional)</summary>
        [XmlElement("fone")]
        public string fone { get; set; }

        /// <summary>#41/#245 - email - Endereço de E-mail (opcional)</summary>
        [XmlElement("email")]
        public string email { get; set; }
    }
}

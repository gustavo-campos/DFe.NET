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
    /// <summary>#50 - enderDest - Tipo Dados do Endereço do destinatário (TEndeDest).</summary>
    [Serializable]
    public class EnderecoDestinatario
    {
        /// <summary>#51 - xLgr - Logradouro</summary>
        [XmlElement("xLgr")]
        public string xLgr { get; set; }

        /// <summary>#52 - nro - Número</summary>
        [XmlElement("nro")]
        public string nro { get; set; }

        /// <summary>#53 - xCpl - Complemento (opcional)</summary>
        [XmlElement("xCpl")]
        public string xCpl { get; set; }

        /// <summary>#54 - xBairro - Bairro</summary>
        [XmlElement("xBairro")]
        public string xBairro { get; set; }

        /// <summary>#55 - cMun - Código do município (tabela do IBGE; 9999999 quando UF = EX)</summary>
        [XmlElement("cMun")]
        public string cMun { get; set; }

        /// <summary>#56 - xMun - Nome do município</summary>
        [XmlElement("xMun")]
        public string xMun { get; set; }

        /// <summary>#57 - CEP - CEP (informar zeros não significativos)</summary>
        [XmlElement("CEP")]
        public string CEP { get; set; }

        /// <summary>#58 - UF - Sigla da UF (aceita EX para destinatário estrangeiro desde a NT 2023.001 v1.01)</summary>
        [XmlIgnore]
        public Estado UF { get; set; }

        /// <summary>Proxy de serialização de <see cref="UF"/> (sigla da UF, tipo TUf).</summary>
        [XmlElement("UF")]
        public string ProxyUF
        {
            get { return UF.GetSiglaUfString(); }
            set { UF = UF.SiglaParaEstado(value); }
        }

        /// <summary>cPais - Código do país, tabela do BACEN (opcional; preencher apenas quando UF = EX; NT 2023.001 v1.01, sem nº no MOC)</summary>
        [XmlElement("cPais")]
        public string cPais { get; set; }

        /// <summary>xPais - Nome do país (opcional; preencher apenas quando UF = EX; NT 2023.001 v1.01, sem nº no MOC)</summary>
        [XmlElement("xPais")]
        public string xPais { get; set; }

        /// <summary>#59 - fone - Telefone (7-12 dígitos; opcional)</summary>
        [XmlElement("fone")]
        public string fone { get; set; }

        /// <summary>#60 - email - Endereço de E-mail (opcional)</summary>
        [XmlElement("email")]
        public string email { get; set; }
    }
}

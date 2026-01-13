using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBUtility
{
    public class DBQueryTransaction : AbstractDBQuery
    {
        List<AbstractDBQuery> transactionQuerys = new List<AbstractDBQuery>();

        public int QuerysCount { get { return transactionQuerys.Count; } }
        public DBQueryTransaction(List<AbstractDBQuery> querys, bool isSelect = false)
        {
            foreach (var query in querys)
            {
                //transactionQuerys = querys;
                transactionQuerys.Add(query);
            }
        
            this.IsSelect = isSelect;
        }
        public DBQueryTransaction(bool isSelect = false)
        {
            this.IsSelect = isSelect;
        }
        public void AddQuery(AbstractDBQuery query)
        {
            transactionQuerys.Add(query);
        }

        public override bool Execute()
        {
            m_result = 0;
            MySqlTransaction tr = null;
            try
            {
                tr = this.conn.BeginTransaction(IsolationLevel.ReadCommitted);
                cmd.Transaction = tr;
                foreach (AbstractDBQuery query in transactionQuerys)
                {
                    try
                    {
                        query.Init(dbManager, conn, cmd);
                        query.Execute();
                        ErrorText += query.ErrorText;
                        //if (ErrorText != null)
                        //{
                        //    break;
                        //}
                    }
                    catch (Exception ex)
                    {
                        ErrorText += query.ErrorText + ex;
                    }
                }

                if (!string.IsNullOrEmpty(ErrorText))
                {
                    //if (!IsSelect)
                    //{
                    //    //tr.Rollback();
                    //    tr.Commit();
                    //}
                    m_result = -1;
                    return false;
                }
                //else
                //{
                //    if (!IsSelect)
                //    {
                //        tr.Commit();
                //    }
                //}
            }
            catch (Exception e)
            {
                //if (!IsSelect)
                //{
                //    tr.Rollback();
                //}
                m_result = -1;
                ErrorText += ErrorLogText(e);
                return false;
            }
            finally
            {
                if (tr != null)
                {
                    tr.Commit();
                }
                if (reader != null)
                {
                    reader.Close();
                }             
               //conn.Close();
            }
            return true;
        }

    }

    public class DBQuerysWithoutTransaction : AbstractDBQuery
    {
        private List<AbstractDBQuery> transactionQuerys = new List<AbstractDBQuery>();

        public List<AbstractDBQuery> TransactionQuerys
        {
            get { return transactionQuerys; }
            set { transactionQuerys = value; }
        }


        public DBQuerysWithoutTransaction(List<AbstractDBQuery> querys)
        {
            transactionQuerys = querys;
        }

        public override bool Execute()
        {
            m_result = 0;
            try
            {

                //tr = this.conn.BeginTransaction(IsolationLevel.ReadCommitted);
                //cmd.Transaction = tr;
                foreach (var query in TransactionQuerys)
                {
                    try
                    {
                        //query.Init(base.dbManager);
                        //query.Open();
                        query.Init(dbManager, conn, cmd);
                        query.Execute();
                        ErrorText += query.ErrorText;
                        //if (ErrorText != null)
                        //{
                        //    break;
                        //}
                    }
                    catch (Exception ex)
                    {
                        ErrorText += ErrorLogText(ex);
                    }
                }

                if (!string.IsNullOrEmpty(ErrorText))
                {
                    m_result = -1;
                    return false;
                }
                else
                {
                    m_result = 1;
                }
            }
            catch (Exception e)
            {

                m_result = -1;
                ErrorText += ErrorLogText(e);
                return false;
            }
            finally
            {
                if (reader != null)
                {
                    reader.Close();
                }             
               //conn.Close();
            }
            return true;
        }
    }
}

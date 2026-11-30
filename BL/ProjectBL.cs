using DAL.Data;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL
{
    public class ProjectBL
    {
        ProjectsDAL dal=new ProjectsDAL();
        public List<Projects> GetAllProjects()
        {
            return dal.GetAllProjects();
        }
        public void AddNewProject(Projects p)
        {
            dal.AddNewProject(p);
        }
    }
}

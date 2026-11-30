using DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Data
{
  public class ProjectsDAL
    {
        Context db = new Context();
        public List<Projects> GetAllProjects()
        {
            return db.Projects.ToList();
        }
        public void AddNewProject(Projects p)
        {
            db.Projects.Add(p);
            db.SaveChanges();
        }

    }
}

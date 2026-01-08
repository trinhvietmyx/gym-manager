using System;
using System.Linq;

namespace QLGYM.GUI.Helpers
{
    public class PaginationHelper
    {
        public int CurrentPage { get; private set; }
        public int PageSize { get; set; }
        public int TotalRecords { get; set; }
        public int TotalPages => TotalRecords == 0 ? 0 : (int)Math.Ceiling((double)TotalRecords / PageSize);
        
        public bool CanGoFirst => CurrentPage > 1;
        public bool CanGoPrevious => CurrentPage > 1;
        public bool CanGoNext => CurrentPage < TotalPages;
        public bool CanGoLast => CurrentPage < TotalPages;

        public PaginationHelper(int pageSize = 15)
        {
            PageSize = pageSize;
            CurrentPage = 1;
        }

        public void FirstPage()
        {
            if (CanGoFirst)
                CurrentPage = 1;
        }

        public void PreviousPage()
        {
            if (CanGoPrevious)
                CurrentPage--;
        }

        public void NextPage()
        {
            if (CanGoNext)
                CurrentPage++;
        }

        public void LastPage()
        {
            if (CanGoLast)
                CurrentPage = TotalPages;
        }

        public void ResetToFirstPage()
        {
            CurrentPage = 1;
        }

        public IQueryable<T> GetPagedData<T>(IQueryable<T> query)
        {
            int skip = (CurrentPage - 1) * PageSize;
            return query.Skip(skip).Take(PageSize);
        }

        public string GetPageInfo()
        {
            if (TotalRecords == 0)
                return "No data";

            int startRecord = (CurrentPage - 1) * PageSize + 1;
            int endRecord = Math.Min(CurrentPage * PageSize, TotalRecords);
            
            return $"Page {CurrentPage} of {TotalPages} (Showing {startRecord}-{endRecord} of {TotalRecords} records)";
        }
    }
}

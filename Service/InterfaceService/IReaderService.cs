using Baibaocao.net.Model.DTO;
using Baibaocao.net.Model.SearchBuilder;
using Baibaocao.net.Repository;
using System.Collections.Generic;

namespace Baibaocao.net.Service.InterfaceService
{
    public interface IReaderService
    {
        List<ReaderDTO> findAll(ReaderSearchBuilder builder);
        void Add(ReaderDTO readerDTO);
        void Update(ReaderDTO readerDTO);
        void Delete(int id);
        int Count();                                 
    }
}

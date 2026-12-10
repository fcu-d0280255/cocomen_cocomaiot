using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.ModelMapper
{
    public static class AutoMapperConverter
    {
        /// <summary>
        /// Convert to Model
        /// </summary>
        /// <typeparam name="From">Source物件泛型</typeparam>
        /// <typeparam name="To">目的物件泛型</typeparam>
        /// <param name="config">MapperConfiguration</param>
        /// <param name="source">Source物件泛型</param>
        /// <param name="destination">目的</param>
        /// <returns></returns>
        public static To ConvertModel<From, To>(this MapperConfiguration config, From source, To destination)
        {
            IMapper mapper = config.CreateMapper();
            return mapper.Map<From, To>(source, destination);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="From"></typeparam>
        /// <typeparam name="To"></typeparam>
        /// <param name="config"></param>
        /// <param name="source"></param>
        /// <returns></returns>
        public static To ConvertModel<From, To>(this MapperConfiguration config, From source)
        {
            IMapper mapper = config.CreateMapper();
            return mapper.Map<From, To>(source);
        }
    }
}
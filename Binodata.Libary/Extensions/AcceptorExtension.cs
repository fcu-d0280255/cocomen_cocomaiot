
namespace Binodata.Libary.Extensions
{
    /// <summary>
    /// Vistor 範式變化版本
    /// 可變遞迴樣板試作一號機
    /// </summary>
    public interface Vistor<T1>
    {
        void visit(T1 accptor);
    }

    public interface Vistor<T1, T2> : Vistor<T2>
    {
        void visit(T1 accptor);
    }

    public interface Vistor<T1, T2, T3> : Vistor<T2, T3>
    {
        void visit(T1 accptor);
    }

    public interface Vistor<T1, T2, T3, T4> : Vistor<T2, T3, T4>
    {
        void visit(T1 accptor);
    }

    public interface Vistor<T1, T2, T3, T4,T5> : Vistor<T2, T3, T4, T5>
    {
        void visit(T1 accptor);
    }

    public interface Vistor<T1, T2, T3, T4, T5,T6> : Vistor<T2, T3, T4, T5,T6>
    {
        void visit(T1 accptor);
    }

    public interface Vistor<T1, T2, T3, T4, T5, T6, T7> : Vistor<T2, T3, T4, T5, T6,T7>
    {
        void visit(T1 accptort);
    }

    public interface Vistor<T1, T2, T3, T4, T5, T6, T7, T8> : Vistor<T2, T3, T4, T5, T6, T7,T8>
    {
        void visit(T1 accptor);
    }

    public interface Vistor<T1, T2, T3, T4, T5, T6, T7, T8,T9> : Vistor<T2, T3, T4, T5, T6, T7, T8,T9>
    {
        void visit(T1 accptor);
    }

    public interface Vistor<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10> : Vistor<T2, T3, T4, T5, T6, T7, T8, T9, T10>
    {
        void visit(T1 accptor);
    }

    public interface Vistor<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10,T11> : Vistor<T2, T3, T4, T5, T6, T7, T8, T9, T10, T11>
    {
        void visit(T1 accptor);
    }

    public interface Vistor<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11,T12> : Vistor<T2, T3, T4, T5, T6, T7, T8, T9, T10, T11,T12>
    {
        void visit(T1 accptor);
    }

    public interface Vistor<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13> : Vistor<T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13>
    {
        void visit(T1 accptor);
    }

    public interface Vistor<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14> : Vistor<T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14>
    {
        void visit(T1 accptor);
    }

    public interface Vistor<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15> : Vistor<T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15>
    {
        void visit(T1 accptor);
    }

    public interface Vistor<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16> : Vistor<T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16>
    {
        void visit(T1 accptor);
    }


    public static class AcceptorExtension
    {
        public static void Accept<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16>(this T16 obj, Vistor<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16> vistor)
            where T1 : class
            where T2 : class
            where T3 : class
            where T4 : class
            where T5 : class
            where T6 : class
            where T7 : class
            where T8 : class
            where T9 : class
            where T10 : class
            where T11 : class
            where T12 : class
            where T13 : class
            where T14 : class
            where T15 : class
            where T16 : class
        {
            if (obj is T1)
                vistor.visit(obj as T1);
            else
                Accept<T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16>(obj, vistor);
        }

        public static void Accept<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15>(this T15 obj, Vistor<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15> vistor)
            where T1 : class
            where T2 : class
            where T3 : class
            where T4 : class
            where T5 : class
            where T6 : class
            where T7 : class
            where T8 : class
            where T9 : class
            where T10 : class
            where T11 : class
            where T12 : class
            where T13 : class
            where T14 : class
            where T15 : class
        {
            if (obj is T1)
                vistor.visit(obj as T1);
            else
                Accept<T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15>(obj, vistor);
        }

        public static void Accept<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14>(this T14 obj, Vistor<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14> vistor)
            where T1 : class
            where T2 : class
            where T3 : class
            where T4 : class
            where T5 : class
            where T6 : class
            where T7 : class
            where T8 : class
            where T9 : class
            where T10 : class
            where T11 : class
            where T12 : class
            where T13 : class
            where T14 : class
        {
            if (obj is T1)
                vistor.visit(obj as T1);
            else
                Accept<T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14>(obj, vistor);
        }

        public static void Accept<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13>(this T13 obj, Vistor<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13> vistor)
            where T1 : class
            where T2 : class
            where T3 : class
            where T4 : class
            where T5 : class
            where T6 : class
            where T7 : class
            where T8 : class
            where T9 : class
            where T10 : class
            where T11 : class
            where T12 : class
            where T13 : class
        {
            if (obj is T1)
                vistor.visit(obj as T1);
            else
                Accept<T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13>(obj, vistor);
        }

        public static void Accept<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12>(this T12 obj, Vistor<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12> vistor)
            where T1 : class
            where T2 : class
            where T3 : class
            where T4 : class
            where T5 : class
            where T6 : class
            where T7 : class
            where T8 : class
            where T9 : class
            where T10 : class
            where T11 : class
            where T12 : class
        {
            if (obj is T1)
                vistor.visit(obj as T1);
            else
                Accept<T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12>(obj, vistor);
        }

        public static void Accept<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11>(this T11 obj, Vistor<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11> vistor)
            where T1 : class
            where T2 : class
            where T3 : class
            where T4 : class
            where T5 : class
            where T6 : class
            where T7 : class
            where T8 : class
            where T9 : class
            where T10 : class
            where T11 : class
        {
            if (obj is T1)
                vistor.visit(obj as T1);
            else
                Accept<T2, T3, T4, T5, T6, T7, T8, T9, T10, T11>(obj, vistor);
        }

        public static void Accept<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(this T10 obj, Vistor<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10> vistor)
            where T1 : class
            where T2 : class
            where T3 : class
            where T4 : class
            where T5 : class
            where T6 : class
            where T7 : class
            where T8 : class
            where T9 : class
            where T10 : class
        {
            if (obj is T1)
                vistor.visit(obj as T1);
            else
                Accept<T2, T3, T4, T5, T6, T7, T8, T9, T10>(obj, vistor);
        }

        public static void Accept<T1, T2, T3, T4, T5, T6, T7, T8, T9>(this T9 obj, Vistor<T1, T2, T3, T4, T5, T6, T7, T8, T9> vistor)
            where T1 : class
            where T2 : class
            where T3 : class
            where T4 : class
            where T5 : class
            where T6 : class
            where T7 : class
            where T8 : class
            where T9 : class
        {
            if (obj is T1)
                vistor.visit(obj as T1);
            else
                Accept<T2, T3, T4, T5, T6, T7, T8, T9>(obj, vistor);
        }

        public static void Accept<T1, T2, T3, T4, T5, T6, T7,T8>(this T8 obj, Vistor<T1, T2, T3, T4, T5, T6, T7, T8> vistor)
            where T1 : class
            where T2 : class
            where T3 : class
            where T4 : class
            where T5 : class
            where T6 : class
            where T7 : class
            where T8 : class
        {
            if (obj is T1)
                vistor.visit(obj as T1);
            else
                Accept<T2, T3, T4, T5, T6, T7, T8>(obj, vistor);
        }

        public static void Accept<T1, T2, T3, T4, T5, T6,T7>(this T7 obj, Vistor<T1, T2, T3, T4, T5, T6, T7> vistor)
            where T1 : class
            where T2 : class
            where T3 : class
            where T4 : class
            where T5 : class
            where T6 : class
            where T7 : class
        {
            if (obj is T1)
                vistor.visit(obj as T1);
            else
                Accept<T2, T3, T4, T5, T6, T7>(obj, vistor);
        }

        public static void Accept<T1, T2, T3, T4, T5,T6>(this T6 obj, Vistor<T1, T2, T3, T4, T5,T6> vistor)
            where T1 : class
            where T2 : class
            where T3 : class
            where T4 : class
            where T5 : class
            where T6 : class
        {
            if (obj is T1)
                vistor.visit(obj as T1);
            else
                Accept<T2, T3, T4, T5,T6>(obj, vistor);
        }

        public static void Accept<T1, T2, T3, T4, T5>(this T5 obj, Vistor<T1, T2, T3, T4, T5> vistor)
            where T1 : class
            where T2 : class
            where T3 : class
            where T4 : class
            where T5 : class
        {
            if (obj is T1)
                vistor.visit(obj as T1);
            else
                Accept<T2, T3, T4, T5>(obj, vistor);
        }

        public static void Accept<T1, T2, T3, T4>(this T4 obj, Vistor<T1, T2, T3, T4> vistor)
            where T1 : class
            where T2 : class
            where T3 : class
            where T4 : class
        {
            if (obj is T1)
                vistor.visit(obj as T1);
            else
                Accept<T2, T3, T4>(obj, vistor);
        }

        public static void Accept<T1, T2, T3>(this T3 obj, Vistor<T1, T2, T3> vistor)
            where T1 : class
            where T2 : class
            where T3 : class
        {
            if (obj is T1)
                vistor.visit(obj as T1);
            else
                Accept<T2, T3>(obj, vistor);
        }

        public static void Accept<T1, T2>(this T2 obj, Vistor<T1, T2> vistor)
            where T1 : class
            where T2 : class
        {
            if (obj is T1)
                vistor.visit(obj as T1);
            else
                Accept<T2>(obj, vistor);
        }

        public static void Accept<T1>(this T1 obj, Vistor<T1> vistor)
            where T1 : class
        {
            vistor.visit(obj as T1);
        }
    }
}

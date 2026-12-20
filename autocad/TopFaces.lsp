(defun c:KEEPTOP (/ ss i ent ed p1 p2 p3 v1 v2 n len nz)

  (vl-load-com)

  (setq ss (ssget "_X" '((0 . "3DFACE"))))

  (if ss
    (progn
      (setq i 0)

      (while (< i (sslength ss))

        (setq ent (ssname ss i))
        (setq ed (entget ent))

        (setq p1 (cdr (assoc 10 ed)))
        (setq p2 (cdr (assoc 11 ed)))
        (setq p3 (cdr (assoc 12 ed)))

        (setq v1 (mapcar '- p2 p1))
        (setq v2 (mapcar '- p3 p1))

        (setq n
          (list
            (- (* (cadr v1) (caddr v2))
               (* (caddr v1) (cadr v2)))
            (- (* (caddr v1) (car v2))
               (* (car v1) (caddr v2)))
            (- (* (car v1) (cadr v2))
               (* (cadr v1) (car v2)))
          )
        )

        (setq len (distance '(0 0 0) n))

        (if (> len 1e-9)
          (progn
            (setq nz (/ (caddr n) len))
            (if (<= nz 0.95)
              (entdel ent)
            )
          )
        )

        (setq i (1+ i))
      )

      (princ "\nFinished. Only top faces remain.")
    )
  )

  (princ)
)
;; ExportPointsToCSV: write the X,Y,Z of every POINT in the drawing to a CSV file.
;; Asks where to save the file.
(defun c:ExportPointsToCSV ( / path file points coords i)
  (setq path (getfiled "Save points as CSV" "points.csv" "csv" 1))
  (cond
    ((null path) (princ "\nCancelled."))
    ((null (setq points (ssget "_X" '((0 . "POINT"))))) (princ "\nNo points found in the drawing."))
    ((null (setq file (open path "w"))) (princ (strcat "\nCannot write to " path)))
    (T
      (write-line "X,Y,Z" file)
      (setq i 0)
      (repeat (sslength points)
        (setq coords (cdr (assoc 10 (entget (ssname points i)))))
        (write-line (strcat (rtos (car coords) 2 6) "," (rtos (cadr coords) 2 6) "," (rtos (caddr coords) 2 6)) file)
        (setq i (1+ i))
      )
      (close file)
      (princ (strcat "\n" (itoa i) " points exported to " path))
    )
  )
  (princ)
)
